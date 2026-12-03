using RIS.Desktop.Models;

namespace RIS.Desktop.Data;

public static class DbInitializer
{
    public static void Initialize()
    {
        using var db = new RisDbContext();
        db.Database.EnsureCreated();
        if (!db.Users.Any())
        {
            Seed(db);
        }
    }

    private static void Seed(RisDbContext db)
    {
        var now = DateTime.Now;

        // 申请科室
        var deptNk = new Department { Code = "NK", Name = "内科" };
        var deptWk = new Department { Code = "WK", Name = "外科" };
        var deptGk = new Department { Code = "GK", Name = "骨科" };
        var deptFck = new Department { Code = "FCK", Name = "妇产科" };
        var deptEk = new Department { Code = "EK", Name = "儿科" };
        var deptJz = new Department { Code = "JZK", Name = "急诊科" };
        var deptMz = new Department { Code = "MZ", Name = "门诊" };
        db.Departments.AddRange(deptNk, deptWk, deptGk, deptFck, deptEk, deptJz, deptMz);
        db.SaveChanges();

        // 设备类型
        var ct = new Modality { Code = "CT", Name = "CT", AETitle = "CT-AE" };
        var dr = new Modality { Code = "DR", Name = "DR", AETitle = "DR-AE" };
        var mr = new Modality { Code = "MR", Name = "MR", AETitle = "MR-AE" };
        var us = new Modality { Code = "US", Name = "超声", AETitle = "US-AE" };
        var cr = new Modality { Code = "CR", Name = "CR", AETitle = "CR-AE" };
        var mg = new Modality { Code = "MG", Name = "乳腺钼靶", AETitle = "MG-AE" };
        db.Modalities.AddRange(ct, dr, mr, us, cr, mg);
        db.SaveChanges();

        // 检查项目
        db.ExamItems.AddRange(
            new ExamItem { Code = "CT-CHEST", Name = "胸部CT平扫", ModalityId = ct.Id, Price = 360 },
            new ExamItem { Code = "CT-HEAD", Name = "头颅CT平扫", ModalityId = ct.Id, Price = 300 },
            new ExamItem { Code = "CT-ABD", Name = "腹部CT增强", ModalityId = ct.Id, Price = 650 },
            new ExamItem { Code = "CT-LUMBAR", Name = "腰椎CT平扫", ModalityId = ct.Id, Price = 380 },
            new ExamItem { Code = "DR-CHEST", Name = "胸部正位片", ModalityId = dr.Id, Price = 80 },
            new ExamItem { Code = "DR-CSPINE", Name = "颈椎正侧位片", ModalityId = dr.Id, Price = 120 },
            new ExamItem { Code = "MR-HEAD", Name = "头颅MR平扫", ModalityId = mr.Id, Price = 750 },
            new ExamItem { Code = "MR-KNEE", Name = "膝关节MR平扫", ModalityId = mr.Id, Price = 700 },
            new ExamItem { Code = "MR-LUMBAR", Name = "腰椎MR平扫", ModalityId = mr.Id, Price = 760 },
            new ExamItem { Code = "US-ABD", Name = "腹部超声", ModalityId = us.Id, Price = 120 },
            new ExamItem { Code = "US-THYROID", Name = "甲状腺超声", ModalityId = us.Id, Price = 100 },
            new ExamItem { Code = "MG-BREAST", Name = "乳腺钼靶", ModalityId = mg.Id, Price = 260 });
        db.SaveChanges();

        // 用户
        db.Users.AddRange(
            new User { Username = "admin", DisplayName = "系统管理员", Role = UserRole.Admin, PasswordHash = PasswordHasher.Hash("admin123"), CreatedAt = now },
            new User { Username = "registrar", DisplayName = "登记员", Role = UserRole.Registrar, PasswordHash = PasswordHasher.Hash("123456"), CreatedAt = now },
            new User { Username = "tech", DisplayName = "放射技师", Role = UserRole.Technician, PasswordHash = PasswordHasher.Hash("123456"), CreatedAt = now },
            new User { Username = "doctor", DisplayName = "诊断医生", Role = UserRole.Doctor, PasswordHash = PasswordHasher.Hash("123456"), CreatedAt = now },
            new User { Username = "auditor", DisplayName = "审核医生", Role = UserRole.Auditor, PasswordHash = PasswordHasher.Hash("123456"), CreatedAt = now });
        db.SaveChanges();

        var registrar = db.Users.First(u => u.Username == "registrar");
        var tech = db.Users.First(u => u.Username == "tech");
        var doctor = db.Users.First(u => u.Username == "doctor");

        // 示例患者
        var p1 = new Patient { PatientNo = "P20261201001", Name = "张三", Gender = Gender.Male, BirthDate = new DateTime(1968, 5, 12), Age = 58, IdCard = "110101196805120013", Phone = "13800000001", MedicalRecordNo = "MR001", CreatedAt = now };
        var p2 = new Patient { PatientNo = "P20261201002", Name = "李四", Gender = Gender.Female, BirthDate = new DateTime(1985, 11, 3), Age = 41, IdCard = "110101198511030024", Phone = "13800000002", MedicalRecordNo = "MR002", CreatedAt = now };
        var p3 = new Patient { PatientNo = "P20261201003", Name = "王五", Gender = Gender.Male, BirthDate = new DateTime(2012, 2, 20), Age = 14, IdCard = "110101201202200035", Phone = "13800000003", MedicalRecordNo = "MR003", CreatedAt = now };
        db.Patients.AddRange(p1, p2, p3);
        db.SaveChanges();

        var itemCtChest = db.ExamItems.First(i => i.Code == "CT-CHEST");
        var itemCtHead = db.ExamItems.First(i => i.Code == "CT-HEAD");
        var itemMrLumbar = db.ExamItems.First(i => i.Code == "MR-LUMBAR");
        var itemUsAbd = db.ExamItems.First(i => i.Code == "US-ABD");
        var itemDrChest = db.ExamItems.First(i => i.Code == "DR-CHEST");

        // 示例检查：覆盖不同状态
        var e1 = new Exam
        {
            ExamNo = "EX202612010001", PatientId = p1.Id, ExamItemId = itemCtChest.Id, ModalityId = ct.Id,
            BodyPart = "胸部", RequestDeptId = deptNk.Id, RequestDoctor = "刘医生",
            ClinicalDiagnosis = "咳嗽咳痰一周，排除肺部感染", Status = ExamStatus.Completed,
            Priority = ExamPriority.Normal, ScheduledTime = now.AddHours(-4), StudyDateTime = now.AddHours(-3),
            TechnicianId = tech.Id, RegisterUserId = registrar.Id, CreatedAt = now, UpdatedAt = now,
        };
        var e2 = new Exam
        {
            ExamNo = "EX202612010002", PatientId = p2.Id, ExamItemId = itemCtHead.Id, ModalityId = ct.Id,
            BodyPart = "头颅", RequestDeptId = deptJz.Id, RequestDoctor = "赵医生",
            ClinicalDiagnosis = "头痛头晕，排除颅内病变", Status = ExamStatus.InProgress,
            Priority = ExamPriority.Urgent, ScheduledTime = now.AddHours(-1), StudyDateTime = now,
            TechnicianId = tech.Id, RegisterUserId = registrar.Id, CreatedAt = now, UpdatedAt = now,
        };
        var e3 = new Exam
        {
            ExamNo = "EX202612010003", PatientId = p3.Id, ExamItemId = itemMrLumbar.Id, ModalityId = mr.Id,
            BodyPart = "腰椎", RequestDeptId = deptGk.Id, RequestDoctor = "孙医生",
            ClinicalDiagnosis = "腰部疼痛，疑似椎间盘突出", Status = ExamStatus.Scheduled,
            Priority = ExamPriority.Normal, ScheduledTime = now.AddHours(2), RegisterUserId = registrar.Id,
            CreatedAt = now, UpdatedAt = now,
        };
        var e4 = new Exam
        {
            ExamNo = "EX202612010004", PatientId = p2.Id, ExamItemId = itemUsAbd.Id, ModalityId = us.Id,
            BodyPart = "腹部", RequestDeptId = deptWk.Id, RequestDoctor = "周医生",
            ClinicalDiagnosis = "右上腹隐痛，排查胆囊结石", Status = ExamStatus.Registered,
            Priority = ExamPriority.Normal, RegisterUserId = registrar.Id, CreatedAt = now, UpdatedAt = now,
        };
        var e5 = new Exam
        {
            ExamNo = "EX202612010005", PatientId = p1.Id, ExamItemId = itemDrChest.Id, ModalityId = dr.Id,
            BodyPart = "胸部", RequestDeptId = deptMz.Id, RequestDoctor = "吴医生",
            ClinicalDiagnosis = "健康体检", Status = ExamStatus.Reported,
            Priority = ExamPriority.Normal, ScheduledTime = now.AddHours(-6), StudyDateTime = now.AddHours(-5),
            TechnicianId = tech.Id, RegisterUserId = registrar.Id, CreatedAt = now, UpdatedAt = now,
        };
        var seedExams = new[] { e1, e2, e3, e4, e5 };
        for (var i = 0; i < seedExams.Length; i++)
        {
            seedExams[i].StudyInstanceUid = $"1.2.826.1.368.2026.20261201.{i + 1:D4}";
        }
        db.Exams.AddRange(seedExams);
        db.SaveChanges();

        // 示例报告
        db.Reports.AddRange(
            new Report
            {
                ExamId = e1.Id, Findings = "双肺纹理清晰，未见明显实变及占位性病变。纵隔居中，心影大小形态正常。",
                Impression = "胸部CT平扫未见明显异常。", Status = ReportStatus.Draft,
                ReportDoctorId = doctor.Id,
            },
            new Report
            {
                ExamId = e5.Id, Findings = "两肺野清晰，肺纹理走行正常。心膈未见异常。",
                Impression = "胸部正位片未见明显异常。", Status = ReportStatus.Pending,
                ReportDoctorId = doctor.Id, ReportTime = now.AddMinutes(-20),
            });
        db.SaveChanges();
    }
}
