using System.Collections.ObjectModel;
using RIS.Desktop.Models;
using RIS.Desktop.Services;

namespace RIS.Desktop.ViewModels;

public class ExamRegisterViewModel : ViewModelBase
{
    private string _patientKeyword = "";
    private Patient? _selectedPatient;
    private Modality? _selectedModality;
    private ExamItem? _selectedExamItem;
    private Department? _selectedDepartment;
    private string _bodyPart = "";
    private string _requestDoctor = "";
    private string _clinicalDiagnosis = "";
    private ComboItem<ExamPriority> _selectedPriority;
    private string? _message;

    public ExamRegisterViewModel()
    {
        PriorityOptions = new List<ComboItem<ExamPriority>>
        {
            new(ExamPriority.Normal, "普通"),
            new(ExamPriority.Urgent, "加急"),
            new(ExamPriority.Emergency, "急诊"),
        };
        _selectedPriority = PriorityOptions[0];

        Modalities = DictionaryService.GetModalities();
        Departments = DictionaryService.GetDepartments();
        SearchPatientCommand = new RelayCommand(SearchPatient);
        SaveCommand = new RelayCommand(Save);

        SearchPatient();
    }

    public List<ComboItem<ExamPriority>> PriorityOptions { get; }

    public List<Modality> Modalities { get; }
    public List<Department> Departments { get; }
    public ObservableCollection<Patient> Patients { get; } = new();
    public ObservableCollection<ExamItem> ExamItems { get; } = new();

    public string PatientKeyword
    {
        get => _patientKeyword;
        set => SetProperty(ref _patientKeyword, value);
    }

    public Patient? SelectedPatient { get => _selectedPatient; set => SetProperty(ref _selectedPatient, value); }

    public Modality? SelectedModality
    {
        get => _selectedModality;
        set
        {
            if (SetProperty(ref _selectedModality, value))
            {
                SelectedExamItem = null;
                LoadExamItems();
            }
        }
    }

    public ExamItem? SelectedExamItem { get => _selectedExamItem; set => SetProperty(ref _selectedExamItem, value); }

    public Department? SelectedDepartment { get => _selectedDepartment; set => SetProperty(ref _selectedDepartment, value); }

    public string BodyPart { get => _bodyPart; set => SetProperty(ref _bodyPart, value); }
    public string RequestDoctor { get => _requestDoctor; set => SetProperty(ref _requestDoctor, value); }
    public string ClinicalDiagnosis { get => _clinicalDiagnosis; set => SetProperty(ref _clinicalDiagnosis, value); }

    public ComboItem<ExamPriority> SelectedPriority
    {
        get => _selectedPriority;
        set => SetProperty(ref _selectedPriority, value);
    }

    public string? Message
    {
        get => _message;
        set => SetProperty(ref _message, value);
    }

    public RelayCommand SearchPatientCommand { get; }
    public RelayCommand SaveCommand { get; }

    private void SearchPatient()
    {
        Patients.Clear();
        foreach (var p in PatientService.Search(PatientKeyword))
            Patients.Add(p);
        Message = null;
    }

    private void LoadExamItems()
    {
        ExamItems.Clear();
        foreach (var item in DictionaryService.GetExamItems(SelectedModality?.Id))
            ExamItems.Add(item);
    }

    private void Save()
    {
        if (SelectedPatient is null)
        {
            Message = "请先选择患者";
            return;
        }
        if (SelectedExamItem is null)
        {
            Message = "请选择检查项目";
            return;
        }

        var exam = new Exam
        {
            PatientId = SelectedPatient.Id,
            ExamItemId = SelectedExamItem.Id,
            ModalityId = SelectedExamItem.ModalityId,
            BodyPart = BodyPart.Trim(),
            RequestDeptId = SelectedDepartment?.Id,
            RequestDoctor = RequestDoctor.Trim(),
            ClinicalDiagnosis = ClinicalDiagnosis.Trim(),
            Priority = SelectedPriority?.Value ?? ExamPriority.Normal,
        };

        var (ok, msg, _) = ExamService.Register(exam);
        Message = msg;
        if (ok)
        {
            BodyPart = "";
            RequestDoctor = "";
            ClinicalDiagnosis = "";
        }
    }
}
