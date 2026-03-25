using ArtemisBanking.Core.Aplication.Dtos.CreditCard;
using ArtemisBanking.Core.Aplication.Dtos.Email;
using ArtemisBanking.Core.Aplication.Dtos.User;
using ArtemisBanking.Core.Aplication.Interfaces;
using ArtemisBanking.Core.Aplication.ViewModels;
using ArtemisBanking.Core.Domain.Common.Enum;
using ArtemisBanking.Core.Domain.Entities;
using ArtemisBanking.Core.Domain.SharedInterfaces;
using AutoMapper;
using InvestmentApp.Core.Application.Helpers;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace ArtemisBanking.Core.Aplication.Services
{
    public class CreditCardService : ICreditCardService
    {
        private readonly IRepositoryFactory _repositoryFactory;
        private readonly IAuthenticationService _authService;
        private readonly IApplicationUserService _userService;
        private readonly IMapper _mapper;
        private readonly IEmailService _emailService;

        public CreditCardService(
            IRepositoryFactory repositoryFactory,
            IAuthenticationService authService,
            IApplicationUserService userService,
            IMapper mapper,
            IEmailService emailService)
        {
            _repositoryFactory = repositoryFactory;
            _authService = authService;
            _userService = userService;
            _mapper = mapper;
            _emailService = emailService;
        }

        public async Task<CreditCardDto> GetByIdAsync(int id)
        {
            var loggedUser = await GetLoggedUser();
            var repo = _repositoryFactory.GetRepository<CreditCard>();

            var card = await repo.GetAsync(
                q => q.Include(c => c.CardTransactions),
                x => x.Id == id && !x.IsDeleted && x.AdminId == loggedUser.ParentApplicationUserId);

            if (card == null)
                throw new ArgumentException("Tarjeta de crédito no encontrada.");

            var dto = _mapper.Map<CreditCardDto>(card);
            var customer = await _userService.GetByIdAsync(card.CustomerId);
            dto.CustomerIdentification = customer?.Identification;
            dto.CustomerFullName = customer != null
                ? $"{customer.FirstName} {customer.LastName}"
                : null;

            return dto;
        }

        public async Task<List<CreditCardDto>> GetAllAsync()
        {
            var loggedUser = await GetLoggedUser();
            var repo = _repositoryFactory.GetRepository<CreditCard>();

            var cards = await repo.GetAllAsync(
                q => q.OrderByDescending(c => c.CreatedDate),
                x => !x.IsDeleted && x.AdminId == loggedUser.ParentApplicationUserId);

            if (cards == null || !cards.Any())
                throw new ArgumentException("No se encontraron tarjetas de crédito.");

            var result = new List<CreditCardDto>();
            foreach (var card in cards)
            {
                var dto = _mapper.Map<CreditCardDto>(card);
                var customer = await _userService.GetByIdAsync(card.CustomerId);
                dto.CustomerIdentification = customer?.Identification;
                dto.CustomerFullName = customer != null
                    ? $"{customer.FirstName} {customer.LastName}"
                    : null;
                result.Add(dto);
            }

            return result;
        }

        public async Task<List<CreditCardDto>> GetByCustomerIdAsync(string customerId)
        {
            var loggedUser = await GetLoggedUser();
            var repo = _repositoryFactory.GetRepository<CreditCard>();

            var cards = await repo.GetAllAsync(
                q => q.OrderByDescending(c => c.CreatedDate),
                x => x.CustomerId == customerId && !x.IsDeleted && x.AdminId == loggedUser.ParentApplicationUserId);

            if (cards == null || !cards.Any())
                throw new ArgumentException("No se encontraron tarjetas para este cliente.");

            return _mapper.Map<List<CreditCardDto>>(cards);
        }

        public async Task<CreditCardDto> CreateAsync(CreditCardViewModel vm)
        {
            var loggedUser = await GetLoggedUser();
            var repo = _repositoryFactory.GetRepository<CreditCard>();

            var cardNumber = await HashHelper.GenerateUniqueCardNumberAsync(repo);
            var cvc = HashHelper.GenerateCvc();
            var hashedCvc = HashHelper.HashCvc(cvc);

            var card = _mapper.Map<CreditCard>(vm);
            card.CardNumber = cardNumber;
            card.AdminId = loggedUser.Id!;
            card.CurrentDebit = 0;
            card.ExpirationDate = DateTime.UtcNow.AddYears(3);
            card.CVC = hashedCvc;
            card.Status = CreditCardStatus.Active;
            card.CutDay = vm.CutDay;
            card.CutProcessed = false;
            card.IsDeleted = false;
            card.CreatedById = loggedUser.Id!;
            card.CreatedDate = DateTime.UtcNow;

            await repo.AddAsync(card);

            var dto = _mapper.Map<CreditCardDto>(card);

            // CVC en texto plano solo se retorna una vez al momento de creación
            // para que el admin se lo entregue al cliente
            dto.CvcPlain = cvc;

            return dto;
        }

        public async Task UpdateCreditLimitAsync(int id, decimal newLimit, int cutDay)
        {
            var loggedUser = await GetLoggedUser();
            var repo = _repositoryFactory.GetRepository<CreditCard>();

            var card = await repo.GetAsync(
                x => x.Id == id && !x.IsDeleted && x.AdminId == loggedUser.ParentApplicationUserId);

            if (card == null)
                throw new ArgumentException("Tarjeta de crédito no encontrada.");

            if (card.Status == CreditCardStatus.Cancelled)
                throw new InvalidOperationException("No se puede modificar una tarjeta cancelada.");

            if (newLimit < card.CurrentDebit)
                throw new InvalidOperationException(
                    "El nuevo límite no puede ser menor a la deuda actual.");

            card.CreditLimit = newLimit;
            card.CutDay = cutDay;
            await repo.UpdateAsync(card);

            var customer = await _userService.GetByIdAsync(card.CustomerId);
            var lastFour = card.CardNumber[^4..];

            await _emailService.SendAsync(new EmailRequestDto
            {
                To = customer.Email,
                Subject = $"Límite de tarjeta actualizado — Artemis Banking",
                BodyLines =
                [
                    $"Estimado/a <strong>{customer.FirstName} {customer.LastName}</strong>,",
                    $"El límite de crédito de tu tarjeta terminada en <strong>{lastFour}</strong> ha sido modificado.",
                    $"Tu nuevo límite aprobado es: <strong>RD$ {newLimit:N2}</strong>.",
                    $"Si no reconoces este cambio, comunícate con nosotros de inmediato."
                ]
            });

        }

        public async Task ProcessCutAsync(int id)
        {
            var repo = _repositoryFactory.GetRepository<CreditCard>();

            var card = await repo.GetAsync(
                x => x.Id == id && !x.IsDeleted);

            if (card == null)
                throw new ArgumentException("Tarjeta no encontrada.");

            if (card.Status == CreditCardStatus.Cancelled)
                throw new InvalidOperationException("No se puede procesar el corte de una tarjeta cancelada.");

            card.BalanceAtCut = card.CurrentDebit;
            card.LastCutDate = DateTime.UtcNow;
            card.PaymentDueDate = DateTime.UtcNow.AddDays(45);

            // Pago mínimo = 5% del saldo al corte
            card.MinimumPayment = card.BalanceAtCut > 0
                ? Math.Max(Math.Round(card.BalanceAtCut * 0.05m, 2), 500)
                : 0;

            card.CutProcessed = true;

            await repo.UpdateAsync(card);
        }

        public async Task PayAsync(int id, decimal amount)
        {
            var repo = _repositoryFactory.GetRepository<CreditCard>();

            var card = await repo.GetAsync(
                x => x.Id == id && !x.IsDeleted);

            if (card == null)
                throw new ArgumentException("Tarjeta no encontrada.");

            if (card.Status == CreditCardStatus.Cancelled)
                throw new InvalidOperationException("No se puede pagar una tarjeta cancelada.");

            if (amount <= 0)
                throw new InvalidOperationException("El monto debe ser mayor a 0.");

            if (amount > card.CurrentDebit)
                throw new InvalidOperationException(
                    "El monto no puede ser mayor a la deuda actual.");

            card.CurrentDebit -= amount;

            // Si saldó completamente y ya pasó el corte  limpiar ciclo
            if (card.CurrentDebit == 0)
            {
                card.BalanceAtCut = 0;
                card.MinimumPayment = 0;
                card.CutProcessed = false;
            }

            await repo.UpdateAsync(card);
        }
        public async Task CancelAsync(int id)
        {
            var loggedUser = await GetLoggedUser();
            var repo = _repositoryFactory.GetRepository<CreditCard>();

            var card = await repo.GetAsync(
                x => x.Id == id && !x.IsDeleted
                     && x.AdminId == loggedUser.ParentApplicationUserId);

            if (card == null)
                throw new ArgumentException("Tarjeta de crédito no encontrada.");

            if (card.Status == CreditCardStatus.Cancelled)
                throw new InvalidOperationException("La tarjeta ya está cancelada.");

            if (card.CurrentDebit > 0)
                throw new InvalidOperationException(
                    "No se puede cancelar la tarjeta mientras tenga deuda pendiente.");

            card.Status = CreditCardStatus.Cancelled;
            await repo.UpdateAsync(card);
        }

        private async Task<ApplicationUserDto> GetLoggedUser()
        {
            return await _authService.GetLoggedInUserAsync();
        }
    }
}