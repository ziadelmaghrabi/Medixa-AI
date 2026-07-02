using BCrypt.Net;
using Medixa_AI.Domain.Entities;
using Medixa_AI.Domain.Enums;
using Medixa_AI.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Medixa_AI.Infrastructure.Data
{
    public static class DataSeeder
    {
        public static async Task SeedData(AppDbContext context)
        {
            if (await context.Employees.AnyAsync() || await context.Patients.AnyAsync() || await context.TestOrders.AnyAsync())
            {
                await ClearExistingDataAsync(context);
            }

            var now = DateTime.UtcNow;
            var baseDate = now.Date.AddDays(-28);

            var specializations = new[]
            {
                new Specialization { Name = "Internal Medicine", Description = "General adult medicine" },
                new Specialization { Name = "Cardiology", Description = "Heart and vascular care" },
                new Specialization { Name = "Endocrinology", Description = "Hormonal and metabolic care" },
                new Specialization { Name = "Pediatrics", Description = "Child and adolescent care" },
                new Specialization { Name = "Dermatology", Description = "Skin and hair care" },
            };
            context.Specializations.AddRange(specializations);
            await context.SaveChangesAsync();

            var employees = new[]
            {
                new Employee { EmployeeID = Guid.NewGuid(), FullName = "Admin User", Role = EmployeeRole.Admin, Phone = "01000000000", Email = "admin@medixa-ai.com", PasswordHash = HashPassword("Admin@123"), Salary = 18000, HireDate = now.AddYears(-3), IsActive = true },
                new Employee { EmployeeID = Guid.NewGuid(), FullName = "Ahmed Saleh", Role = EmployeeRole.Technician, Phone = "01010000001", Email = "tech.ahmed@medixa-ai.com", PasswordHash = HashPassword("Tech@123"), Salary = 8200, HireDate = now.AddYears(-2), IsActive = true },
                new Employee { EmployeeID = Guid.NewGuid(), FullName = "Lina Adel", Role = EmployeeRole.Technician, Phone = "01010000002", Email = "tech.lina@medixa-ai.com", PasswordHash = HashPassword("Tech@123"), Salary = 8100, HireDate = now.AddYears(-2).AddMonths(-4), IsActive = true },
                new Employee { EmployeeID = Guid.NewGuid(), FullName = "Youssef Omar", Role = EmployeeRole.Technician, Phone = "01010000003", Email = "tech.youssef@medixa-ai.com", PasswordHash = HashPassword("Tech@123"), Salary = 8300, HireDate = now.AddYears(-1).AddMonths(-8), IsActive = true },
                new Employee { EmployeeID = Guid.NewGuid(), FullName = "Noura Mostafa", Role = EmployeeRole.Receptionist, Phone = "01020000001", Email = "reception.noura@medixa-ai.com", PasswordHash = HashPassword("Rec@123"), Salary = 6200, HireDate = now.AddYears(-1), IsActive = true },
                new Employee { EmployeeID = Guid.NewGuid(), FullName = "Tarek Yassin", Role = EmployeeRole.Receptionist, Phone = "01020000002", Email = "reception.tarek@medixa-ai.com", PasswordHash = HashPassword("Rec@123"), Salary = 6100, HireDate = now.AddMonths(-10), IsActive = true },
            };
            context.Employees.AddRange(employees);
            await context.SaveChangesAsync();

            var labTests = new[]
            {
                new LabTest { TestID = Guid.NewGuid(), TestName = "Complete Blood Count", Description = "Routine blood composition screening", Category = "Hematology", Price = 180, SampleType = "Blood", Unit = "cells/uL", IsActive = true },
                new LabTest { TestID = Guid.NewGuid(), TestName = "Fasting Blood Glucose", Description = "Blood sugar measurement after fasting", Category = "Biochemistry", Price = 120, SampleType = "Blood", Unit = "mg/dL", IsActive = true },
                new LabTest { TestID = Guid.NewGuid(), TestName = "HbA1c", Description = "Average blood sugar over 3 months", Category = "Biochemistry", Price = 220, SampleType = "Blood", Unit = "%", IsActive = true },
                new LabTest { TestID = Guid.NewGuid(), TestName = "Lipid Profile", Description = "Cholesterol and triglyceride panel", Category = "Cardiology", Price = 260, SampleType = "Blood", Unit = "mg/dL", IsActive = true },
                new LabTest { TestID = Guid.NewGuid(), TestName = "Creatinine", Description = "Kidney function marker", Category = "Biochemistry", Price = 150, SampleType = "Blood", Unit = "mg/dL", IsActive = true },
                new LabTest { TestID = Guid.NewGuid(), TestName = "ALT", Description = "Liver enzyme marker", Category = "Biochemistry", Price = 140, SampleType = "Blood", Unit = "U/L", IsActive = true },
                new LabTest { TestID = Guid.NewGuid(), TestName = "Vitamin D", Description = "Vitamin D level assessment", Category = "Nutritional", Price = 300, SampleType = "Blood", Unit = "ng/mL", IsActive = true },
                new LabTest { TestID = Guid.NewGuid(), TestName = "TSH", Description = "Thyroid stimulating hormone", Category = "Endocrinology", Price = 240, SampleType = "Blood", Unit = "mIU/L", IsActive = true },
                new LabTest { TestID = Guid.NewGuid(), TestName = "Ferritin", Description = "Iron storage marker", Category = "Hematology", Price = 210, SampleType = "Blood", Unit = "ng/mL", IsActive = true },
                new LabTest { TestID = Guid.NewGuid(), TestName = "Urinalysis", Description = "Basic urine analysis", Category = "Clinical Chemistry", Price = 100, SampleType = "Urine", Unit = "report", IsActive = true },
            };
            context.LabTests.AddRange(labTests);
            await context.SaveChangesAsync();

            context.TestNormalRanges.AddRange(new[]
            {
                new TestNormalRange { TestID = labTests[0].TestID, Gender = null, MinAge = 0, MaxAge = 120, MinValue = 4000, MaxValue = 11000, Unit = "cells/uL" },
                new TestNormalRange { TestID = labTests[1].TestID, Gender = null, MinAge = 0, MaxAge = 120, MinValue = 70, MaxValue = 99, Unit = "mg/dL" },
                new TestNormalRange { TestID = labTests[2].TestID, Gender = null, MinAge = 0, MaxAge = 120, MinValue = 4.0m, MaxValue = 5.6m, Unit = "%" },
                new TestNormalRange { TestID = labTests[3].TestID, Gender = null, MinAge = 0, MaxAge = 120, MinValue = 120, MaxValue = 200, Unit = "mg/dL" },
                new TestNormalRange { TestID = labTests[4].TestID, Gender = null, MinAge = 0, MaxAge = 120, MinValue = 0.6m, MaxValue = 1.3m, Unit = "mg/dL" },
                new TestNormalRange { TestID = labTests[5].TestID, Gender = null, MinAge = 0, MaxAge = 120, MinValue = 7, MaxValue = 56, Unit = "U/L" },
                new TestNormalRange { TestID = labTests[6].TestID, Gender = null, MinAge = 0, MaxAge = 120, MinValue = 20, MaxValue = 50, Unit = "ng/mL" },
                new TestNormalRange { TestID = labTests[7].TestID, Gender = null, MinAge = 0, MaxAge = 120, MinValue = 0.4m, MaxValue = 4.0m, Unit = "mIU/L" },
                new TestNormalRange { TestID = labTests[8].TestID, Gender = null, MinAge = 0, MaxAge = 120, MinValue = 30, MaxValue = 400, Unit = "ng/mL" }
            });
            context.TestPrerequisites.AddRange(new[]
            {
                new TestPrerequisite { TestID = labTests[1].TestID, InstructionText = "Fast for 8 hours before sample collection.", FastingHours = 8, IsMandatory = true },
                new TestPrerequisite { TestID = labTests[3].TestID, InstructionText = "Preferably fasting before lipid profile.", FastingHours = 10, IsMandatory = false },
                new TestPrerequisite { TestID = labTests[6].TestID, InstructionText = "Avoid high-dose supplements for 24 hours before test.", FastingHours = null, IsMandatory = false }
            });
            context.TestCheckupPolicies.AddRange(new[]
            {
                new TestCheckupPolicy { TestID = labTests[1].TestID, RecommendedEveryMonths = 6, IsMandatoryForAgeAbove = 40, IsMandatoryForGender = null, Notes = "Useful for diabetes screening." },
                new TestCheckupPolicy { TestID = labTests[3].TestID, RecommendedEveryMonths = 12, IsMandatoryForAgeAbove = 35, IsMandatoryForGender = null, Notes = "Useful for cardiovascular monitoring." }
            });
            context.TestMedicalRules.AddRange(new[]
            {
                new TestMedicalRule { TestID = labTests[1].TestID, Gender = null, MinAge = 0, MaxAge = 120, MinValue = 70, MaxValue = 99, RiskLevel = RiskLevel.MediumRisk, AdviceText = "Monitor fasting glucose and review diet.", SuggestedSpecializationID = specializations[2].SpecializationID },
                new TestMedicalRule { TestID = labTests[3].TestID, Gender = null, MinAge = 0, MaxAge = 120, MinValue = 120, MaxValue = 200, RiskLevel = RiskLevel.MediumRisk, AdviceText = "Review lipid profile with cardiology if persistent.", SuggestedSpecializationID = specializations[1].SpecializationID }
            });
            await context.SaveChangesAsync();

            var doctors = new[]
            {
                new Doctor { DoctorID = Guid.NewGuid(), FullName = "Dr. Huda El-Sayed", SpecializationID = specializations[0].SpecializationID, Phone = "01130000001", Email = "huda.el-sayed@medixa-ai.com", PasswordHash = HashPassword("Doctor@123"), ClinicName = "Medixa Internal Clinic", IsActive = true },
                new Doctor { DoctorID = Guid.NewGuid(), FullName = "Dr. Karim Nabil", SpecializationID = specializations[1].SpecializationID, Phone = "01130000002", Email = "karim.nabil@medixa-ai.com", PasswordHash = HashPassword("Doctor@123"), ClinicName = "Medixa Cardio Unit", IsActive = true },
                new Doctor { DoctorID = Guid.NewGuid(), FullName = "Dr. Sara Amin", SpecializationID = specializations[2].SpecializationID, Phone = "01130000003", Email = "sara.amin@medixa-ai.com", PasswordHash = HashPassword("Doctor@123"), ClinicName = "Medixa Endocrine Room", IsActive = true },
                new Doctor { DoctorID = Guid.NewGuid(), FullName = "Dr. Omar Farouk", SpecializationID = specializations[3].SpecializationID, Phone = "01130000004", Email = "omar.farouk@medixa-ai.com", PasswordHash = HashPassword("Doctor@123"), ClinicName = "Medixa Pediatrics", IsActive = true },
                new Doctor { DoctorID = Guid.NewGuid(), FullName = "Dr. Dalia Youssef", SpecializationID = specializations[4].SpecializationID, Phone = "01130000005", Email = "dalia.youssef@medixa-ai.com", PasswordHash = HashPassword("Doctor@123"), ClinicName = "Medixa Skin Care", IsActive = true },
            };
            context.Doctors.AddRange(doctors);
            await context.SaveChangesAsync();

            var patientBlueprints = new[]
            {
                new { FullName = "Mona Hassan", NationalID = "29805140100012", Phone = "01040000001", Email = "mona.hassan@example.com", Gender = Gender.Female, Birth = new DateOnly(1992, 5, 14), Address = "12 Tahrir St, Cairo", BloodType = "A+", MedicalNote = "Type 2 Diabetes - regular monitoring" },
                new { FullName = "Ahmed Khaled", NationalID = "30112220100013", Phone = "01040000002", Email = "ahmed.khaled@example.com", Gender = Gender.Male, Birth = new DateOnly(1988, 11, 22), Address = "55 Nile Corniche, Giza", BloodType = "O+", MedicalNote = "Hypertension - cardiovascular follow-up" },
                new { FullName = "Sarah Mahmoud", NationalID = "29903080100014", Phone = "01040000003", Email = "sarah.mahmoud@example.com", Gender = Gender.Female, Birth = new DateOnly(1996, 3, 8), Address = "8 Lotus St, Nasr City", BloodType = "B+", MedicalNote = "Pregnancy - prenatal care" },
                new { FullName = "Youssef Adel", NationalID = "30209150100015", Phone = "01040000004", Email = "youssef.adel@example.com", Gender = Gender.Male, Birth = new DateOnly(2001, 9, 15), Address = "14 El Nozha, Cairo", BloodType = "AB+", MedicalNote = "Routine checkup - student athlete" },
                new { FullName = "Nadia Ibrahim", NationalID = "29306190100016", Phone = "01040000005", Email = "nadia.ibrahim@example.com", Gender = Gender.Female, Birth = new DateOnly(1985, 6, 19), Address = "27 Dokki St, Giza", BloodType = "A-", MedicalNote = "Thyroid disorder - endocrinology follow-up" },
                new { FullName = "Mahmoud Salem", NationalID = "29704020100017", Phone = "01040000006", Email = "mahmoud.salem@example.com", Gender = Gender.Male, Birth = new DateOnly(1990, 4, 2), Address = "4 Heliopolis Ave, Cairo", BloodType = "O-", MedicalNote = "Post-surgery recovery - liver function monitoring" },
                new { FullName = "Reem Fathy", NationalID = "30010110100018", Phone = "01040000007", Email = "reem.fathy@example.com", Gender = Gender.Female, Birth = new DateOnly(1998, 10, 11), Address = "19 Maadi Ring Rd, Cairo", BloodType = "B-", MedicalNote = "Anemia - hematology follow-up" },
                new { FullName = "Hassan Mostafa", NationalID = "28912170100019", Phone = "01040000008", Email = "hassan.mostafa@example.com", Gender = Gender.Male, Birth = new DateOnly(1989, 12, 17), Address = "90 Mohandessin St, Giza", BloodType = "A+", MedicalNote = "Kidney disease - renal function monitoring" },
                new { FullName = "Mariam Tamer", NationalID = "30103050100020", Phone = "01040000009", Email = "mariam.tamer@example.com", Gender = Gender.Female, Birth = new DateOnly(2000, 3, 5), Address = "3 Zamalek Rd, Cairo", BloodType = "O+", MedicalNote = "Dermatitis - dermatology consultation" },
                new { FullName = "Omar Sherif", NationalID = "29409090100021", Phone = "01040000010", Email = "omar.sherif@example.com", Gender = Gender.Male, Birth = new DateOnly(1994, 9, 9), Address = "7 October Gardens, Giza", BloodType = "B+", MedicalNote = "Sports injury - orthopedic follow-up" },
                new { FullName = "Laila Nasser", NationalID = "29607040100022", Phone = "01040000011", Email = "laila.nasser@example.com", Gender = Gender.Female, Birth = new DateOnly(1993, 7, 4), Address = "24 New Cairo, Cairo", BloodType = "AB-", MedicalNote = "Vitamin D deficiency - nutritional follow-up" },
                new { FullName = "Karim Atef", NationalID = "30302020100023", Phone = "01040000012", Email = "karim.atef@example.com", Gender = Gender.Male, Birth = new DateOnly(2002, 2, 2), Address = "41 Sheraton, Cairo", BloodType = "O+", MedicalNote = "Routine health screening - annual checkup" },
                new { FullName = "Fatima Ali", NationalID = "28501230100024", Phone = "01040000013", Email = "fatima.ali@example.com", Gender = Gender.Female, Birth = new DateOnly(1980, 12, 30), Address = "15 Abbas El Akkad, Nasr City", BloodType = "A+", MedicalNote = "Chronic hypertension - cardiology care" },
                new { FullName = "Mohamed Fawzy", NationalID = "29008150100025", Phone = "01040000014", Email = "mohamed.fawzy@example.com", Gender = Gender.Male, Birth = new DateOnly(1975, 8, 15), Address = "33 Gameat El Dowal, Giza", BloodType = "B+", MedicalNote = "Diabetes complications - nephrology referral" },
                new { FullName = "Aya Kamal", NationalID = "30506070100026", Phone = "01040000015", Email = "aya.kamal@example.com", Gender = Gender.Female, Birth = new DateOnly(1995, 6, 7), Address = "9 El Galaa St, Cairo", BloodType = "O-", MedicalNote = "PCOS - endocrinology management" },
                new { FullName = "Tarek Hany", NationalID = "28703200100027", Phone = "01040000016", Email = "tarek.hany@example.com", Gender = Gender.Male, Birth = new DateOnly(1983, 3, 20), Address = "22 Salah Salem, Cairo", BloodType = "AB+", MedicalNote = "Gastritis - gastroenterology follow-up" },
                new { FullName = "Nour El Huda", NationalID = "30109250100028", Phone = "01040000017", Email = "nour.elhuda@example.com", Gender = Gender.Female, Birth = new DateOnly(1997, 9, 25), Address = "18 El Marg, Cairo", BloodType = "A-", MedicalNote = "Allergy testing - immunology consultation" },
                new { FullName = "Amr Diab", NationalID = "29204100100029", Phone = "01040000018", Email = "amr.diab@example.com", Gender = Gender.Male, Birth = new DateOnly(1986, 4, 10), Address = "6 Ramses St, Cairo", BloodType = "O+", MedicalNote = "Pre-employment health screening" },
                new { FullName = "Salma Essam", NationalID = "30401180100030", Phone = "01040000019", Email = "salma.essam@example.com", Gender = Gender.Female, Birth = new DateOnly(1999, 11, 18), Address = "11 El Horreya, Alexandria", BloodType = "B-", MedicalNote = "Migraine - neurology consultation" },
                new { FullName = "Khaled Samy", NationalID = "28805220100031", Phone = "01040000020", Email = "khaled.samy@example.com", Gender = Gender.Male, Birth = new DateOnly(1984, 5, 22), Address = "40 El Thawra, Helwan", BloodType = "A+", MedicalNote = "Respiratory infection - pulmonary follow-up" },
            };

            var patients = patientBlueprints.Select((p, index) => new Patient
            {
                PatientID = Guid.NewGuid(),
                FullName = p.FullName,
                NationalID = p.NationalID,
                Phone = p.Phone,
                Email = p.Email,
                PasswordHash = HashPassword("Patient@123"),
                Gender = p.Gender,
                DateOfBirth = p.Birth,
                Address = p.Address,
                BloodType = p.BloodType,
                RegistrationDate = baseDate.AddDays(index * 2),
                IsActive = true
            }).ToList();
            context.Patients.AddRange(patients);
            await context.SaveChangesAsync();

            var membershipCategories = new[]
            {
                new MembershipCategory { CategoryID = Guid.NewGuid(), CategoryName = "Silver", DiscountPercentage = 5, PointsMultiplier = 1.0m, Description = "Basic outpatient membership" },
                new MembershipCategory { CategoryID = Guid.NewGuid(), CategoryName = "Gold", DiscountPercentage = 10, PointsMultiplier = 1.5m, Description = "Frequent visitor membership" },
                new MembershipCategory { CategoryID = Guid.NewGuid(), CategoryName = "Platinum", DiscountPercentage = 15, PointsMultiplier = 2.0m, Description = "Premium wellness membership" },
            };
            context.MembershipCategories.AddRange(membershipCategories);
            await context.SaveChangesAsync();

            var memberships = patients.Take(9).Select((patient, index) => new PatientMembership
            {
                MembershipID = Guid.NewGuid(),
                PatientID = patient.PatientID,
                CategoryID = membershipCategories[index % membershipCategories.Length].CategoryID,
                PointsBalance = 120 + index * 35,
                StartDate = DateOnly.FromDateTime(baseDate.AddDays(-30)),
                ExpiryDate = DateOnly.FromDateTime(baseDate.AddDays(335)),
                IsActive = true
            }).ToList();
            context.PatientMemberships.AddRange(memberships);
            await context.SaveChangesAsync();

            var appointments = new List<Appointment>();
            var orders = new List<TestOrder>();
            var orderDetails = new List<OrderDetail>();
            var results = new List<TestResult>();
            var aiInterpretations = new List<AIInterpretation>();
            var payments = new List<Payment>();
            var snapshots = new List<HealthMetricSnapshot>();
            var recommendations = new List<CheckupRecommendation>();
            var rnd = new Random(42);

            for (var i = 0; i < patients.Count; i++)
            {
                var patient = patients[i];
                var primaryDoctor = doctors[i % doctors.Length];
                var secondaryDoctor = doctors[(i + 2) % doctors.Length];
                var receptionist = employees[4 + (i % 2)];
                var technician = employees[1 + (i % 3)];

                appointments.Add(new Appointment
                {
                    AppointmentID = Guid.NewGuid(),
                    PatientID = patient.PatientID,
                    DoctorID = primaryDoctor.DoctorID,
                    AppointmentDate = baseDate.AddDays(i * 2).AddHours(9 + (i % 4)),
                    Purpose = i % 2 == 0 ? "Routine follow-up" : "Lab review and consultation",
                    Notes = i % 3 == 0 ? "Bring previous lab reports." : "Arrive 15 minutes early.",
                    Status = i % 5 == 0 ? AppointmentStatus.Completed : i % 5 == 1 ? AppointmentStatus.Scheduled : i % 5 == 2 ? AppointmentStatus.NoShow : AppointmentStatus.Scheduled,
                    ReminderSent = i % 2 == 0,
                    CreatedAt = baseDate.AddDays(i * 2).AddHours(8)
                });

                // Add second appointment for some patients to show ongoing care
                if (i % 3 == 0)
                {
                    appointments.Add(new Appointment
                    {
                        AppointmentID = Guid.NewGuid(),
                        PatientID = patient.PatientID,
                        DoctorID = secondaryDoctor.DoctorID,
                        AppointmentDate = baseDate.AddDays(i * 2 + 7).AddHours(10 + (i % 3)),
                        Purpose = "Specialist consultation",
                        Notes = "Referral from primary care physician.",
                        Status = AppointmentStatus.Scheduled,
                        ReminderSent = false,
                        CreatedAt = baseDate.AddDays(i * 2).AddHours(12)
                    });
                }

                for (var orderIndex = 0; orderIndex < 2; orderIndex++)
                {
                    var orderStatus = (i + orderIndex) % 5 == 0
                        ? OrderStatus.Cancelled
                        : (i + orderIndex) % 2 == 0
                            ? OrderStatus.Completed
                            : OrderStatus.Pending;

                    var orderDate = baseDate.AddDays(i * 2 + orderIndex).AddHours(10 + orderIndex);
                    var order = new TestOrder
                    {
                        OrderID = Guid.NewGuid(),
                        PatientID = patient.PatientID,
                        DoctorID = orderIndex == 1 && i % 4 == 0 ? secondaryDoctor.DoctorID : primaryDoctor.DoctorID,
                        OrderDate = orderDate,
                        TotalAmount = 0,
                        Status = orderStatus,
                        Notes = orderIndex == 0 
                            ? $"Initial lab panel for {patientBlueprints[i].MedicalNote.Split('-')[0].Trim().ToLower()} monitoring." 
                            : $"Follow-up tests to track {patientBlueprints[i].MedicalNote.Split('-')[0].Trim().ToLower()} progress.",
                        CreatedByEmployeeID = receptionist.EmployeeID,
                        CreatedAt = orderDate.AddMinutes(-15)
                    };

                    // Select tests based on patient medical condition
                    var testsForOrder = new List<LabTest>();
                    
                    // Diabetes patients get glucose-related tests
                    if (i == 0 || i == 13) // Mona Hassan, Mohamed Fawzy
                    {
                        testsForOrder.Add(labTests[1]); // Fasting Blood Glucose
                        testsForOrder.Add(labTests[2]); // HbA1c
                        testsForOrder.Add(labTests[3]); // Lipid Profile
                    }
                    // Hypertension/Cardio patients get lipid and cardiac tests
                    else if (i == 1 || i == 12) // Ahmed Khaled, Fatima Ali
                    {
                        testsForOrder.Add(labTests[3]); // Lipid Profile
                        testsForOrder.Add(labTests[0]); // Complete Blood Count
                        testsForOrder.Add(labTests[4]); // Creatinine
                    }
                    // Thyroid patients get TSH
                    else if (i == 4) // Nadia Ibrahim
                    {
                        testsForOrder.Add(labTests[7]); // TSH
                        testsForOrder.Add(labTests[0]); // Complete Blood Count
                    }
                    // Anemia patients get hematology tests
                    else if (i == 6) // Reem Fathy
                    {
                        testsForOrder.Add(labTests[0]); // Complete Blood Count
                        testsForOrder.Add(labTests[8]); // Ferritin
                        testsForOrder.Add(labTests[6]); // Vitamin D
                    }
                    // Kidney patients get renal function tests
                    else if (i == 7) // Hassan Mostafa
                    {
                        testsForOrder.Add(labTests[4]); // Creatinine
                        testsForOrder.Add(labTests[0]); // Complete Blood Count
                        testsForOrder.Add(labTests[9]); // Urinalysis
                    }
                    // Vitamin D deficiency
                    else if (i == 10) // Laila Nasser
                    {
                        testsForOrder.Add(labTests[6]); // Vitamin D
                        testsForOrder.Add(labTests[0]); // Complete Blood Count
                        testsForOrder.Add(labTests[8]); // Ferritin
                    }
                    // Pregnancy
                    else if (i == 2) // Sarah Mahmoud
                    {
                        testsForOrder.Add(labTests[0]); // Complete Blood Count
                        testsForOrder.Add(labTests[1]); // Fasting Blood Glucose
                        testsForOrder.Add(labTests[4]); // Creatinine
                    }
                    // Default routine panel
                    else
                    {
                        testsForOrder.Add(labTests[(i + orderIndex) % labTests.Length]);
                        testsForOrder.Add(labTests[(i + orderIndex + 3) % labTests.Length]);
                    }

                    var orderTotal = 0m;
                    foreach (var test in testsForOrder)
                    {
                        var detailCompleted = orderStatus == OrderStatus.Completed;
                        var detailId = Guid.NewGuid();
                        DateTime? completedAt = detailCompleted ? orderDate.AddHours(2 + orderIndex) : null;

                        orderDetails.Add(new OrderDetail
                        {
                            OrderDetailID = detailId,
                            OrderID = order.OrderID,
                            TestID = test.TestID,
                            Price = test.Price,
                            Status = detailCompleted ? TestStatus.Completed : TestStatus.Pending,
                            IsAbnormal = detailCompleted && (i + orderIndex) % 4 == 0,
                            CompletedAt = completedAt
                        });

                        orderTotal += test.Price;

                        if (detailCompleted)
                        {
                            var normalRange = context.TestNormalRanges.Local.FirstOrDefault(r => r.TestID == test.TestID)
                                ?? await context.TestNormalRanges.FirstOrDefaultAsync(r => r.TestID == test.TestID);
                            var min = normalRange?.MinValue ?? 1m;
                            var max = normalRange?.MaxValue ?? 10m;
                            
                            // Generate medically realistic result values based on patient condition
                            decimal resultValue;
                            string resultText;
                            RiskLevel riskLevel;
                            
                            // Diabetes patients - elevated glucose
                            if ((i == 0 || i == 13) && (test.TestName.Contains("Glucose") || test.TestName.Contains("HbA1c")))
                            {
                                resultValue = max + 1.5m; // Elevated
                                resultText = $"{test.TestName} shows elevated levels consistent with diabetes management review.";
                                riskLevel = RiskLevel.MediumRisk;
                            }
                            // Hypertension patients - lipid profile
                            else if ((i == 1 || i == 12) && test.TestName.Contains("Lipid"))
                            {
                                resultValue = max + 0.8m; // Elevated
                                resultText = $"{test.TestName} indicates elevated cholesterol requiring dietary modification.";
                                riskLevel = RiskLevel.MediumRisk;
                            }
                            // Thyroid patients - abnormal TSH
                            else if (i == 4 && test.TestName.Contains("TSH"))
                            {
                                resultValue = max + 2.0m; // Elevated
                                resultText = $"{test.TestName} elevated, consistent with hypothyroidism pattern.";
                                riskLevel = RiskLevel.MediumRisk;
                            }
                            // Anemia patients - low hemoglobin
                            else if (i == 6 && test.TestName.Contains("Blood"))
                            {
                                resultValue = min - 0.5m; // Low
                                resultText = $"{test.TestName} shows reduced hemoglobin, consistent with anemia.";
                                riskLevel = RiskLevel.MediumRisk;
                            }
                            // Kidney patients - elevated creatinine
                            else if (i == 7 && test.TestName.Contains("Creatinine"))
                            {
                                resultValue = max + 0.3m; // Elevated
                                resultText = $"{test.TestName} slightly elevated, monitoring renal function recommended.";
                                riskLevel = RiskLevel.MediumRisk;
                            }
                            // Vitamin D deficiency
                            else if (i == 10 && test.TestName.Contains("Vitamin"))
                            {
                                resultValue = min - 5.0m; // Low
                                resultText = $"{test.TestName} significantly below normal range, supplementation recommended.";
                                riskLevel = RiskLevel.MediumRisk;
                            }
                            // Normal results for others
                            else
                            {
                                resultValue = min + ((max - min) * 0.55m);
                                resultText = $"{test.TestName} within normal clinical range.";
                                riskLevel = RiskLevel.Normal;
                            }
                            
                            var technicianEmployee = employees[(i + orderIndex) % 3 + 1];

                            var result = new TestResult
                            {
                                ResultID = Guid.NewGuid(),
                                OrderDetailID = detailId,
                                ResultValue = Math.Round(resultValue, 2),
                                ResultText = resultText,
                                ResultDate = completedAt ?? orderDate.AddHours(3),
                                TechnicianID = technicianEmployee.EmployeeID,
                                Notes = $"Processed by {technicianEmployee.FullName}. Quality control verified.",
                                CreatedAt = completedAt ?? orderDate.AddHours(3)
                            };
                            results.Add(result);

                            // AI interpretation based on result
                            string aiSummary;
                            int? suggestedSpecialization = null;
                            
                            if (riskLevel == RiskLevel.MediumRisk)
                            {
                                if (test.TestName.Contains("Glucose") || test.TestName.Contains("HbA1c"))
                                {
                                    aiSummary = "Elevated glucose levels detected. Consider endocrinology consultation for diabetes management optimization.";
                                    suggestedSpecialization = specializations[2].SpecializationID;
                                }
                                else if (test.TestName.Contains("Lipid"))
                                {
                                    aiSummary = "Elevated lipid profile detected. Cardiology consultation recommended for cardiovascular risk assessment.";
                                    suggestedSpecialization = specializations[1].SpecializationID;
                                }
                                else if (test.TestName.Contains("TSH"))
                                {
                                    aiSummary = "Abnormal thyroid function detected. Endocrinology follow-up recommended for thyroid disorder management.";
                                    suggestedSpecialization = specializations[2].SpecializationID;
                                }
                                else if (test.TestName.Contains("Blood"))
                                {
                                    aiSummary = "Abnormal blood count detected. Hematology consultation recommended for further evaluation.";
                                    suggestedSpecialization = specializations[0].SpecializationID;
                                }
                                else
                                {
                                    aiSummary = $"Abnormal {test.TestName} result detected. Specialist consultation recommended for clinical correlation.";
                                    suggestedSpecialization = specializations[0].SpecializationID;
                                }
                            }
                            else
                            {
                                aiSummary = $"{test.TestName} result within normal range. Continue routine monitoring as per clinical guidelines.";
                            }

                            aiInterpretations.Add(new AIInterpretation
                            {
                                InterpretationID = Guid.NewGuid(),
                                ResultID = result.ResultID,
                                RiskLevel = riskLevel,
                                SummaryText = aiSummary,
                                SuggestedSpecializationID = suggestedSpecialization,
                                GeneratedAt = (completedAt ?? orderDate.AddHours(3)).AddMinutes(12)
                            });
                        }
                    }

                    order.TotalAmount = orderTotal;
                    orders.Add(order);

                    if (orderStatus == OrderStatus.Completed)
                    {
                        // More realistic payment scenarios
                        PaymentMethod paymentMethod;
                        if (i % 3 == 0)
                            paymentMethod = PaymentMethod.Visa;
                        else if (i % 3 == 1)
                            paymentMethod = PaymentMethod.Cash;
                        else
                            paymentMethod = PaymentMethod.Insurance;

                        // Apply membership discount if patient has membership
                        var membership = memberships.FirstOrDefault(m => m.PatientID == patient.PatientID);
                        var discountAmount = membership != null ? orderTotal * (membership.Category.DiscountPercentage / 100m) : 0m;
                        var finalAmount = orderTotal - discountAmount;

                        payments.Add(new Payment
                        {
                            PaymentID = Guid.NewGuid(),
                            OrderID = order.OrderID,
                            PaymentDate = orderDate.AddHours(1),
                            AmountPaid = finalAmount,
                            PaymentMethod = paymentMethod,
                            PaymentStatus = PaymentStatus.Paid,
                            TransactionReference = paymentMethod == PaymentMethod.Insurance 
                                ? $"INS-{i:00}{orderIndex:00}-{order.OrderID.ToString("N").Substring(0, 8)}"
                                : $"TXN-{i:00}{orderIndex:00}-{order.OrderID.ToString("N").Substring(0, 8)}"
                        });
                    }

                    if ((i + orderIndex) % 4 == 0)
                    {
                        recommendations.Add(new CheckupRecommendation
                        {
                            RecommendationID = Guid.NewGuid(),
                            PatientID = patient.PatientID,
                            TestID = labTests[(i + orderIndex) % labTests.Length].TestID,
                            SuggestedDate = DateOnly.FromDateTime(orderDate.AddDays(30)),
                            Reason = "Routine follow-up after mixed lab findings.",
                            Status = RecommendationStatus.Pending,
                            CreatedAt = orderDate.AddHours(4)
                        });
                    }
                }

                snapshots.Add(new HealthMetricSnapshot
                {
                    SnapshotID = Guid.NewGuid(),
                    PatientID = patient.PatientID,
                    TestID = labTests[i % labTests.Length].TestID,
                    LastValue = 60 + (i * 3),
                    TrendType = i % 3 == 0 ? TrendType.Increasing : i % 3 == 1 ? TrendType.Decreasing : TrendType.Stable,
                    CalculatedAt = baseDate.AddDays(i * 2).AddHours(18)
                });
            }

            context.TestOrders.AddRange(orders);
            await context.SaveChangesAsync();

            context.OrderDetails.AddRange(orderDetails);
            await context.SaveChangesAsync();

            context.TestResults.AddRange(results);
            context.AIInterpretations.AddRange(aiInterpretations);
            context.Payments.AddRange(payments);
            context.CheckupRecommendations.AddRange(recommendations);
            context.HealthMetricSnapshots.AddRange(snapshots);
            await context.SaveChangesAsync();

            Console.WriteLine("Medixa realistic demo data seeded successfully.");
            Console.WriteLine($"Employees: {employees.Length} (Admin: 1, Technicians: 3, Receptionists: 2)");
            Console.WriteLine($"Doctors: {doctors.Length} (5 specializations)");
            Console.WriteLine($"Patients: {patients.Count} (with diverse medical conditions)");
            Console.WriteLine($"Test Orders: {orders.Count} (showing patient-doctor-receptionist interactions)");
            Console.WriteLine($"Test Results: {results.Count} (processed by technicians)");
            Console.WriteLine($"Appointments: {appointments.Count} (including specialist referrals)");
            Console.WriteLine($"Payments: {payments.Count} (Cash, Visa, Insurance with membership discounts)");
            Console.WriteLine($"AI Interpretations: {aiInterpretations.Count} (with specialist recommendations)");
        }

        private static async Task ClearExistingDataAsync(AppDbContext context)
        {
            context.AIInterpretations.RemoveRange(await context.AIInterpretations.ToListAsync());
            context.TestResults.RemoveRange(await context.TestResults.ToListAsync());
            context.Payments.RemoveRange(await context.Payments.ToListAsync());
            context.HealthMetricSnapshots.RemoveRange(await context.HealthMetricSnapshots.ToListAsync());
            context.UploadedMedicalFiles.RemoveRange(await context.UploadedMedicalFiles.ToListAsync());
            context.PatientMemberships.RemoveRange(await context.PatientMemberships.ToListAsync());
            context.CheckupRecommendations.RemoveRange(await context.CheckupRecommendations.ToListAsync());
            await context.SaveChangesAsync();

            context.Appointments.RemoveRange(await context.Appointments.ToListAsync());
            context.OrderDetails.RemoveRange(await context.OrderDetails.ToListAsync());
            await context.SaveChangesAsync();

            context.TestOrders.RemoveRange(await context.TestOrders.ToListAsync());
            context.TestMedicalRules.RemoveRange(await context.TestMedicalRules.ToListAsync());
            context.TestCheckupPolicies.RemoveRange(await context.TestCheckupPolicies.ToListAsync());
            context.TestPrerequisites.RemoveRange(await context.TestPrerequisites.ToListAsync());
            context.TestNormalRanges.RemoveRange(await context.TestNormalRanges.ToListAsync());
            await context.SaveChangesAsync();

            context.Doctors.RemoveRange(await context.Doctors.ToListAsync());
            context.Patients.RemoveRange(await context.Patients.ToListAsync());
            context.Employees.RemoveRange(await context.Employees.ToListAsync());
            context.LabTests.RemoveRange(await context.LabTests.ToListAsync());
            context.Specializations.RemoveRange(await context.Specializations.ToListAsync());
            context.MembershipCategories.RemoveRange(await context.MembershipCategories.ToListAsync());
            await context.SaveChangesAsync();
        }

        private static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }
    }
}
