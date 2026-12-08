namespace EcommerceRentTools.Models;

public class WhatsAppOptions
{
    public string PhoneNumber { get; set; } = string.Empty;
    public string CountryCode { get; set; } = "598";

    public string InternationalPhoneNumber
    {
        get
        {
            var number = new string(PhoneNumber.Where(char.IsDigit).ToArray());
            return number.StartsWith("0") ? CountryCode + number[1..] : number;
        }
    }
}
