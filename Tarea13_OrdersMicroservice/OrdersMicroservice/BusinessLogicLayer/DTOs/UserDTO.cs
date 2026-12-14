namespace BusinessLogicLayer.DTOs;

/// <summary>Usuario que devuelve el microservicio de usuarios.</summary>
public record UserDTO(Guid UserID, string? Email, string? PersonName, string? Gender);
