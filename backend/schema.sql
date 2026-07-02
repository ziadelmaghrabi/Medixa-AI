CREATE TABLE [Employees] (
    [EmployeeID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [FullName] nvarchar(150) NOT NULL,
    [Role] tinyint NOT NULL,
    [Phone] nvarchar(20) NULL,
    [Email] nvarchar(150) NULL,
    [PasswordHash] nvarchar(max) NULL,
    [Salary] decimal(18,2) NOT NULL,
    [HireDate] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Employees] PRIMARY KEY ([EmployeeID])
);
GO


CREATE TABLE [LabTests] (
    [TestID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [TestName] nvarchar(150) NOT NULL,
    [Description] nvarchar(1000) NULL,
    [Category] nvarchar(100) NULL,
    [Price] decimal(18,2) NOT NULL,
    [SampleType] nvarchar(50) NULL,
    [Unit] nvarchar(50) NULL,
    [IsActive] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_LabTests] PRIMARY KEY ([TestID])
);
GO


CREATE TABLE [MembershipCategories] (
    [CategoryID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [CategoryName] nvarchar(100) NOT NULL,
    [DiscountPercentage] decimal(5,2) NOT NULL,
    [PointsMultiplier] decimal(5,2) NOT NULL,
    [Description] nvarchar(500) NULL,
    CONSTRAINT [PK_MembershipCategories] PRIMARY KEY ([CategoryID])
);
GO


CREATE TABLE [Patients] (
    [PatientID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [FullName] nvarchar(150) NOT NULL,
    [NationalID] nvarchar(20) NOT NULL,
    [Phone] nvarchar(20) NULL,
    [Email] nvarchar(150) NULL,
    [PasswordHash] nvarchar(max) NULL,
    [Gender] tinyint NULL,
    [DateOfBirth] date NULL,
    [Address] nvarchar(300) NULL,
    [BloodType] nvarchar(5) NULL,
    [RegistrationDate] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Patients] PRIMARY KEY ([PatientID])
);
GO


CREATE TABLE [Specializations] (
    [SpecializationID] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [Description] nvarchar(500) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Specializations] PRIMARY KEY ([SpecializationID])
);
GO


CREATE TABLE [TestCheckupPolicies] (
    [PolicyID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [TestID] uniqueidentifier NOT NULL,
    [RecommendedEveryMonths] int NOT NULL,
    [IsMandatoryForAgeAbove] int NULL,
    [IsMandatoryForGender] tinyint NULL,
    [Notes] nvarchar(500) NULL,
    CONSTRAINT [PK_TestCheckupPolicies] PRIMARY KEY ([PolicyID]),
    CONSTRAINT [FK_TestCheckupPolicies_LabTests_TestID] FOREIGN KEY ([TestID]) REFERENCES [LabTests] ([TestID]) ON DELETE CASCADE
);
GO


CREATE TABLE [TestNormalRanges] (
    [RangeID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [TestID] uniqueidentifier NOT NULL,
    [Gender] tinyint NULL,
    [MinAge] int NOT NULL,
    [MaxAge] int NOT NULL,
    [MinValue] decimal(18,4) NOT NULL,
    [MaxValue] decimal(18,4) NOT NULL,
    [Unit] nvarchar(50) NULL,
    CONSTRAINT [PK_TestNormalRanges] PRIMARY KEY ([RangeID]),
    CONSTRAINT [FK_TestNormalRanges_LabTests_TestID] FOREIGN KEY ([TestID]) REFERENCES [LabTests] ([TestID]) ON DELETE CASCADE
);
GO


CREATE TABLE [TestPrerequisites] (
    [PrerequisiteID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [TestID] uniqueidentifier NOT NULL,
    [InstructionText] nvarchar(500) NOT NULL,
    [FastingHours] int NULL,
    [IsMandatory] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_TestPrerequisites] PRIMARY KEY ([PrerequisiteID]),
    CONSTRAINT [FK_TestPrerequisites_LabTests_TestID] FOREIGN KEY ([TestID]) REFERENCES [LabTests] ([TestID]) ON DELETE CASCADE
);
GO


CREATE TABLE [CheckupRecommendations] (
    [RecommendationID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [PatientID] uniqueidentifier NOT NULL,
    [TestID] uniqueidentifier NULL,
    [SuggestedDate] date NOT NULL,
    [Reason] nvarchar(1000) NULL,
    [Status] tinyint NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_CheckupRecommendations] PRIMARY KEY ([RecommendationID]),
    CONSTRAINT [FK_CheckupRecommendations_LabTests_TestID] FOREIGN KEY ([TestID]) REFERENCES [LabTests] ([TestID]) ON DELETE SET NULL,
    CONSTRAINT [FK_CheckupRecommendations_Patients_PatientID] FOREIGN KEY ([PatientID]) REFERENCES [Patients] ([PatientID]) ON DELETE CASCADE
);
GO


CREATE TABLE [HealthMetricSnapshots] (
    [SnapshotID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [PatientID] uniqueidentifier NOT NULL,
    [TestID] uniqueidentifier NOT NULL,
    [LastValue] decimal(18,4) NOT NULL,
    [TrendType] tinyint NOT NULL,
    [CalculatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_HealthMetricSnapshots] PRIMARY KEY ([SnapshotID]),
    CONSTRAINT [FK_HealthMetricSnapshots_LabTests_TestID] FOREIGN KEY ([TestID]) REFERENCES [LabTests] ([TestID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_HealthMetricSnapshots_Patients_PatientID] FOREIGN KEY ([PatientID]) REFERENCES [Patients] ([PatientID]) ON DELETE CASCADE
);
GO


CREATE TABLE [PatientMemberships] (
    [MembershipID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [PatientID] uniqueidentifier NOT NULL,
    [CategoryID] uniqueidentifier NOT NULL,
    [PointsBalance] int NOT NULL,
    [StartDate] date NOT NULL,
    [ExpiryDate] date NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_PatientMemberships] PRIMARY KEY ([MembershipID]),
    CONSTRAINT [FK_PatientMemberships_MembershipCategories_CategoryID] FOREIGN KEY ([CategoryID]) REFERENCES [MembershipCategories] ([CategoryID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_PatientMemberships_Patients_PatientID] FOREIGN KEY ([PatientID]) REFERENCES [Patients] ([PatientID]) ON DELETE CASCADE
);
GO


CREATE TABLE [UploadedMedicalFiles] (
    [FileID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [PatientID] uniqueidentifier NOT NULL,
    [FileName] nvarchar(200) NOT NULL,
    [FilePath] nvarchar(500) NOT NULL,
    [ExtractedText] nvarchar(max) NULL,
    [Processed] bit NOT NULL,
    [UploadedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_UploadedMedicalFiles] PRIMARY KEY ([FileID]),
    CONSTRAINT [FK_UploadedMedicalFiles_Patients_PatientID] FOREIGN KEY ([PatientID]) REFERENCES [Patients] ([PatientID]) ON DELETE CASCADE
);
GO


CREATE TABLE [Doctors] (
    [DoctorID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [FullName] nvarchar(150) NOT NULL,
    [Phone] nvarchar(20) NULL,
    [Email] nvarchar(150) NULL,
    [SpecializationID] int NOT NULL,
    [ClinicName] nvarchar(200) NULL,
    [PasswordHash] nvarchar(max) NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_Doctors] PRIMARY KEY ([DoctorID]),
    CONSTRAINT [FK_Doctors_Specializations_SpecializationID] FOREIGN KEY ([SpecializationID]) REFERENCES [Specializations] ([SpecializationID]) ON DELETE NO ACTION
);
GO


CREATE TABLE [TestMedicalRules] (
    [RuleID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [TestID] uniqueidentifier NOT NULL,
    [Gender] tinyint NULL,
    [MinAge] int NULL,
    [MaxAge] int NULL,
    [MinValue] decimal(18,4) NOT NULL,
    [MaxValue] decimal(18,4) NOT NULL,
    [RiskLevel] tinyint NOT NULL,
    [AdviceText] nvarchar(1000) NOT NULL,
    [SuggestedSpecializationID] int NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_TestMedicalRules] PRIMARY KEY ([RuleID]),
    CONSTRAINT [FK_TestMedicalRules_LabTests_TestID] FOREIGN KEY ([TestID]) REFERENCES [LabTests] ([TestID]) ON DELETE CASCADE,
    CONSTRAINT [FK_TestMedicalRules_Specializations_SuggestedSpecializationID] FOREIGN KEY ([SuggestedSpecializationID]) REFERENCES [Specializations] ([SpecializationID]) ON DELETE SET NULL
);
GO


CREATE TABLE [Appointments] (
    [AppointmentID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [PatientID] uniqueidentifier NOT NULL,
    [DoctorID] uniqueidentifier NULL,
    [AppointmentDate] datetime2 NOT NULL,
    [Purpose] nvarchar(200) NULL,
    [Status] tinyint NOT NULL,
    [ReminderSent] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Appointments] PRIMARY KEY ([AppointmentID]),
    CONSTRAINT [FK_Appointments_Doctors_DoctorID] FOREIGN KEY ([DoctorID]) REFERENCES [Doctors] ([DoctorID]) ON DELETE SET NULL,
    CONSTRAINT [FK_Appointments_Patients_PatientID] FOREIGN KEY ([PatientID]) REFERENCES [Patients] ([PatientID]) ON DELETE CASCADE
);
GO


CREATE TABLE [TestOrders] (
    [OrderID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [PatientID] uniqueidentifier NOT NULL,
    [DoctorID] uniqueidentifier NULL,
    [OrderDate] datetime2 NOT NULL,
    [TotalAmount] decimal(18,2) NOT NULL,
    [Status] tinyint NOT NULL,
    [Notes] nvarchar(500) NULL,
    [CreatedByEmployeeID] uniqueidentifier NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_TestOrders] PRIMARY KEY ([OrderID]),
    CONSTRAINT [FK_TestOrders_Doctors_DoctorID] FOREIGN KEY ([DoctorID]) REFERENCES [Doctors] ([DoctorID]) ON DELETE SET NULL,
    CONSTRAINT [FK_TestOrders_Employees_CreatedByEmployeeID] FOREIGN KEY ([CreatedByEmployeeID]) REFERENCES [Employees] ([EmployeeID]) ON DELETE SET NULL,
    CONSTRAINT [FK_TestOrders_Patients_PatientID] FOREIGN KEY ([PatientID]) REFERENCES [Patients] ([PatientID]) ON DELETE NO ACTION
);
GO


CREATE TABLE [OrderDetails] (
    [OrderDetailID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [OrderID] uniqueidentifier NOT NULL,
    [TestID] uniqueidentifier NOT NULL,
    [Price] decimal(18,2) NOT NULL,
    [Status] tinyint NOT NULL,
    [IsAbnormal] bit NOT NULL,
    [CompletedAt] datetime2 NULL,
    CONSTRAINT [PK_OrderDetails] PRIMARY KEY ([OrderDetailID]),
    CONSTRAINT [FK_OrderDetails_LabTests_TestID] FOREIGN KEY ([TestID]) REFERENCES [LabTests] ([TestID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_OrderDetails_TestOrders_OrderID] FOREIGN KEY ([OrderID]) REFERENCES [TestOrders] ([OrderID]) ON DELETE CASCADE
);
GO


CREATE TABLE [Payments] (
    [PaymentID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [OrderID] uniqueidentifier NOT NULL,
    [PaymentDate] datetime2 NOT NULL,
    [AmountPaid] decimal(18,2) NOT NULL,
    [PaymentMethod] tinyint NOT NULL,
    [PaymentStatus] tinyint NOT NULL,
    [TransactionReference] nvarchar(100) NULL,
    CONSTRAINT [PK_Payments] PRIMARY KEY ([PaymentID]),
    CONSTRAINT [FK_Payments_TestOrders_OrderID] FOREIGN KEY ([OrderID]) REFERENCES [TestOrders] ([OrderID]) ON DELETE NO ACTION
);
GO


CREATE TABLE [TestResults] (
    [ResultID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [OrderDetailID] uniqueidentifier NOT NULL,
    [ResultValue] decimal(18,4) NOT NULL,
    [ResultText] nvarchar(500) NULL,
    [ResultDate] datetime2 NOT NULL,
    [TechnicianID] uniqueidentifier NOT NULL,
    [Notes] nvarchar(500) NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_TestResults] PRIMARY KEY ([ResultID]),
    CONSTRAINT [FK_TestResults_Employees_TechnicianID] FOREIGN KEY ([TechnicianID]) REFERENCES [Employees] ([EmployeeID]) ON DELETE NO ACTION,
    CONSTRAINT [FK_TestResults_OrderDetails_OrderDetailID] FOREIGN KEY ([OrderDetailID]) REFERENCES [OrderDetails] ([OrderDetailID]) ON DELETE CASCADE
);
GO


CREATE TABLE [AIInterpretations] (
    [InterpretationID] uniqueidentifier NOT NULL DEFAULT (NEWSEQUENTIALID()),
    [ResultID] uniqueidentifier NOT NULL,
    [RiskLevel] tinyint NOT NULL,
    [SummaryText] nvarchar(1500) NOT NULL,
    [SuggestedSpecializationID] int NULL,
    [GeneratedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_AIInterpretations] PRIMARY KEY ([InterpretationID]),
    CONSTRAINT [FK_AIInterpretations_Specializations_SuggestedSpecializationID] FOREIGN KEY ([SuggestedSpecializationID]) REFERENCES [Specializations] ([SpecializationID]) ON DELETE SET NULL,
    CONSTRAINT [FK_AIInterpretations_TestResults_ResultID] FOREIGN KEY ([ResultID]) REFERENCES [TestResults] ([ResultID]) ON DELETE CASCADE
);
GO


CREATE UNIQUE INDEX [IX_AIInterpretations_ResultID] ON [AIInterpretations] ([ResultID]);
GO


CREATE INDEX [IX_AIInterpretations_SuggestedSpecializationID] ON [AIInterpretations] ([SuggestedSpecializationID]);
GO


CREATE INDEX [IX_Appointments_DoctorID] ON [Appointments] ([DoctorID]);
GO


CREATE INDEX [IX_Appointments_PatientID] ON [Appointments] ([PatientID]);
GO


CREATE INDEX [IX_CheckupRecommendations_PatientID] ON [CheckupRecommendations] ([PatientID]);
GO


CREATE INDEX [IX_CheckupRecommendations_TestID] ON [CheckupRecommendations] ([TestID]);
GO


CREATE INDEX [IX_Doctors_SpecializationID] ON [Doctors] ([SpecializationID]);
GO


CREATE INDEX [IX_HealthMetricSnapshots_PatientID] ON [HealthMetricSnapshots] ([PatientID]);
GO


CREATE INDEX [IX_HealthMetricSnapshots_TestID] ON [HealthMetricSnapshots] ([TestID]);
GO


CREATE INDEX [IX_OrderDetails_OrderID] ON [OrderDetails] ([OrderID]);
GO


CREATE INDEX [IX_OrderDetails_TestID] ON [OrderDetails] ([TestID]);
GO


CREATE INDEX [IX_PatientMemberships_CategoryID] ON [PatientMemberships] ([CategoryID]);
GO


CREATE INDEX [IX_PatientMemberships_PatientID] ON [PatientMemberships] ([PatientID]);
GO


CREATE UNIQUE INDEX [IX_Patients_NationalID] ON [Patients] ([NationalID]);
GO


CREATE INDEX [IX_Patients_Phone] ON [Patients] ([Phone]);
GO


CREATE UNIQUE INDEX [IX_Payments_OrderID] ON [Payments] ([OrderID]);
GO


CREATE INDEX [IX_TestCheckupPolicies_TestID] ON [TestCheckupPolicies] ([TestID]);
GO


CREATE INDEX [IX_TestMedicalRules_SuggestedSpecializationID] ON [TestMedicalRules] ([SuggestedSpecializationID]);
GO


CREATE INDEX [IX_TestMedicalRules_TestID] ON [TestMedicalRules] ([TestID]);
GO


CREATE INDEX [IX_TestNormalRanges_TestID] ON [TestNormalRanges] ([TestID]);
GO


CREATE INDEX [IX_TestOrders_CreatedByEmployeeID] ON [TestOrders] ([CreatedByEmployeeID]);
GO


CREATE INDEX [IX_TestOrders_DoctorID] ON [TestOrders] ([DoctorID]);
GO


CREATE INDEX [IX_TestOrders_PatientID] ON [TestOrders] ([PatientID]);
GO


CREATE INDEX [IX_TestPrerequisites_TestID] ON [TestPrerequisites] ([TestID]);
GO


CREATE UNIQUE INDEX [IX_TestResults_OrderDetailID] ON [TestResults] ([OrderDetailID]);
GO


CREATE INDEX [IX_TestResults_TechnicianID] ON [TestResults] ([TechnicianID]);
GO


CREATE INDEX [IX_UploadedMedicalFiles_PatientID] ON [UploadedMedicalFiles] ([PatientID]);
GO


