namespace SagaOnion.Order.Application.DTOs;

public record PaymentDto(string CardName, string CardNumber, string Expiration, string CVV);
