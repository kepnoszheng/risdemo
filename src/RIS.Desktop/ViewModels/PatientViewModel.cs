using System.Collections.ObjectModel;
using RIS.Desktop.Models;
using RIS.Desktop.Services;

namespace RIS.Desktop.ViewModels;

public class PatientViewModel : ViewModelBase
{
    private string _searchKeyword = "";
    private Patient? _selectedPatient;
    private string _name = "";
    private ComboItem<Gender>? _selectedGender;
    private DateTime? _birthDate;
    private string _age = "";
    private string _idCard = "";
    private string _phone = "";
    private string _medicalRecordNo = "";
    private string? _message;
    private int? _editingId;

    public PatientViewModel()
    {
        GenderOptions = new List<ComboItem<Gender>>
        {
            new(Gender.Male, "男"),
            new(Gender.Female, "女"),
            new(Gender.Unknown, "未知"),
        };
        SelectedGender = GenderOptions[0];

        SearchCommand = new RelayCommand(Search);
        NewCommand = new RelayCommand(New);
        SaveCommand = new RelayCommand(Save);

        Search();
    }

    public List<ComboItem<Gender>> GenderOptions { get; }

    public ObservableCollection<Patient> Patients { get; } = new();

    public string SearchKeyword
    {
        get => _searchKeyword;
        set => SetProperty(ref _searchKeyword, value);
    }

    public Patient? SelectedPatient
    {
        get => _selectedPatient;
        set
        {
            if (SetProperty(ref _selectedPatient, value) && value is not null)
            {
                LoadIntoForm(value);
            }
        }
    }

    public string Name { get => _name; set => SetProperty(ref _name, value); }
    public ComboItem<Gender>? SelectedGender { get => _selectedGender; set => SetProperty(ref _selectedGender, value); }
    public DateTime? BirthDate { get => _birthDate; set => SetProperty(ref _birthDate, value); }
    public string Age { get => _age; set => SetProperty(ref _age, value); }
    public string IdCard { get => _idCard; set => SetProperty(ref _idCard, value); }
    public string Phone { get => _phone; set => SetProperty(ref _phone, value); }
    public string MedicalRecordNo { get => _medicalRecordNo; set => SetProperty(ref _medicalRecordNo, value); }

    public string? Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public RelayCommand SearchCommand { get; }
    public RelayCommand NewCommand { get; }
    public RelayCommand SaveCommand { get; }

    private void Search()
    {
        Patients.Clear();
        foreach (var p in PatientService.Search(SearchKeyword))
            Patients.Add(p);
        Message = null;
    }

    private void New()
    {
        _editingId = null;
        SelectedPatient = null;
        Name = "";
        SelectedGender = GenderOptions[0];
        BirthDate = null;
        Age = "";
        IdCard = "";
        Phone = "";
        MedicalRecordNo = "";
        Message = null;
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            Message = "患者姓名不能为空";
            return;
        }

        var gender = SelectedGender?.Value ?? Gender.Unknown;
        int? age = int.TryParse(Age, out int a) ? a : null;

        var patient = new Patient
        {
            Id = _editingId ?? 0,
            Name = Name.Trim(),
            Gender = gender,
            BirthDate = BirthDate,
            Age = age,
            IdCard = IdCard.Trim(),
            Phone = Phone.Trim(),
            MedicalRecordNo = MedicalRecordNo.Trim(),
        };

        if (_editingId is null)
        {
            var (ok, msg, created) = PatientService.Create(patient);
            Message = msg;
            if (ok && created is not null)
            {
                _editingId = created.Id;
                SelectedPatient = created;
            }
        }
        else
        {
            var (ok, msg) = PatientService.Update(patient);
            Message = msg;
        }

        if (_editingId is not null)
            Search();
    }

    private void LoadIntoForm(Patient p)
    {
        _editingId = p.Id;
        Name = p.Name;
        SelectedGender = GenderOptions.FirstOrDefault(g => g.Value == p.Gender) ?? GenderOptions[0];
        BirthDate = p.BirthDate;
        Age = p.Age?.ToString() ?? "";
        IdCard = p.IdCard;
        Phone = p.Phone;
        MedicalRecordNo = p.MedicalRecordNo;
        Message = null;
    }
}
