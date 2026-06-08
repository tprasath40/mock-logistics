using System.ComponentModel.DataAnnotations;

namespace DotnetLogistics.DTOs;

public class UpdateRequestReturnDTO
{
    [Required]
    public int id;
    public int orderId;
}