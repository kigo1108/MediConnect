using MediConnect.Domain.Entities;

public class Patient
{
    public Guid Id {  get; private set; }
    public string FullName { get; private set; } = null!;
    public DateTime DateOfBirth { get; private set; }
    public string? NationalId { get; private set; }
    public string? PhoneNumber { get; private set; }
    public bool? IsMale { get; private set; }

    public virtual User User { get; private set; }
    public virtual List<Appointment> Appointments { get; private set; } 

    private Patient() { }
    public void UpdatePatient ( DateTime date, string? nationalId,  string? phoneNumber, bool? isMale)
    {
              
        
        if (date > DateTime.UtcNow) 
        {
            throw new ArgumentException("ngày sinh không được lớn hơn ngày hiện tại");
        }
         DateOfBirth = date; NationalId = nationalId; PhoneNumber = phoneNumber; IsMale = isMale;

    }

    public Patient(Guid id, string fullName)
    {
        Id = id;
        FullName = fullName;
    }
    
    
}