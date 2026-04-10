public class Patient
{
    public Guid Id {  get; private set; }
    public string FullName {  get;private set; }
    public DateTime DateOfBirth { get;private set; }
    public string? NationalId { get; private set; }
    public string? PhoneNumber { get; private set; }
    public bool IsMale { get; private set; }


    private Patient() { }
    public Patient (Guid id,string name, DateTime date, string? nationalId,  string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("tên bệnh nhân không được để trống");
                
        }
        if (date > DateTime.UtcNow) 
        {
            throw new ArgumentException("ngày sinh không được lớn hơn ngày hiện tại");
        }
        Id = id;  FullName = name; DateOfBirth = date; NationalId = nationalId; PhoneNumber = phoneNumber;

    }

    public Patient(Guid id, string fullName)
    {
        Id = id;
        FullName = fullName;
    }
}