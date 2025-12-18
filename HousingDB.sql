CREATE TABLE [dbo].[Accounts] (
    [AccountID]    INT            IDENTITY (1, 1) NOT NULL,
    [Username]     NVARCHAR (50)  NOT NULL,
    [PasswordHash] NVARCHAR (255) NOT NULL,
    [Role]         NVARCHAR (50)  NULL,
    [StudentID]    INT            NULL,
    [EmployeeID]   INT            NULL,
    PRIMARY KEY CLUSTERED ([AccountID] ASC),
    UNIQUE NONCLUSTERED ([Username] ASC),
    FOREIGN KEY ([StudentID]) REFERENCES [dbo].[Students] ([StudentID]) ON DELETE SET NULL ON UPDATE CASCADE,
    FOREIGN KEY ([EmployeeID]) REFERENCES [dbo].[Employees] ([EmployeeID]),
    CHECK ([Role]=N'طالب' OR [Role]=N'موظف' OR [Role]=N'مدير')
);

CREATE TABLE [dbo].[Buildings] (
    [BuildingID]   INT            IDENTITY (1, 1) NOT NULL,
    [BuildingName] NVARCHAR (100) NOT NULL,
    [Location]     NVARCHAR (100) NULL,
    [Floors]       INT            NOT NULL,
    [Capacity]     INT            NOT NULL,
    [Status]       NVARCHAR (20)  DEFAULT (N'نشط') NOT NULL,
    PRIMARY KEY CLUSTERED ([BuildingID] ASC)
);

CREATE TABLE [dbo].[Employees] (
    [EmployeeID]   INT            IDENTITY (1, 1) NOT NULL,
    [EmployeeName] NVARCHAR (100) NOT NULL,
    [Role]         NVARCHAR (50)  NULL,
    [Phone]        NVARCHAR (20)  NULL,
    [Email]        NVARCHAR (100) NULL,
    [Status]       NVARCHAR (50)  NULL,
    [BuildingID]   INT            NULL,
    PRIMARY KEY CLUSTERED ([EmployeeID] ASC),
    FOREIGN KEY ([BuildingID]) REFERENCES [dbo].[Buildings] ([BuildingID]) ON DELETE SET NULL ON UPDATE CASCADE,
    CHECK ([Role]=N'مدير' OR [Role]=N'فني صيانة' OR [Role]=N'مشرف' OR [Role]=N'إداري'),
    CHECK ([Status]=N'غير نشط' OR [Status]=N'نشط')
);

  CREATE TABLE [dbo].[FinancialTransactions] (
    [TransactionID]   INT             IDENTITY (1, 1) NOT NULL,
    [StudentID]       INT             NULL,
    [EmployeeID]      INT             NULL,
    [Amount]          DECIMAL (10, 2) NOT NULL,
    [TransactionType] NVARCHAR (50)   NULL,
    [TransactionDate] DATETIME        DEFAULT (getdate()) NULL,
    [Description]     NVARCHAR (255)  NULL,
    PRIMARY KEY CLUSTERED ([TransactionID] ASC),
    FOREIGN KEY ([StudentID]) REFERENCES [dbo].[Students] ([StudentID]) ON DELETE SET NULL ON UPDATE CASCADE,
    FOREIGN KEY ([EmployeeID]) REFERENCES [dbo].[Employees] ([EmployeeID]),
    CHECK ([TransactionType]=N'مصاريف صيانة' OR [TransactionType]=N'راتب موظف' OR [TransactionType]=N'رسوم طالب')
);

CREATE TABLE [dbo].[Notifications] (
    [NotificationID] INT            IDENTITY (1, 1) NOT NULL,
    [SenderID]       INT            NULL,
    [ReceiverID]     INT            NULL,
    [Message]        NVARCHAR (MAX) NOT NULL,
    [SentDate]       DATETIME       DEFAULT (getdate()) NULL,
    [IsRead]         BIT            DEFAULT ((0)) NULL,
    PRIMARY KEY CLUSTERED ([NotificationID] ASC),
    FOREIGN KEY ([SenderID]) REFERENCES [dbo].[Employees] ([EmployeeID]) ON DELETE SET NULL ON UPDATE CASCADE,
    FOREIGN KEY ([ReceiverID]) REFERENCES [dbo].[Students] ([StudentID])
);

CREATE TABLE [dbo].[RequestsComplaints] (
    [RequestID]   INT            IDENTITY (1, 1) NOT NULL,
    [Type]        NVARCHAR (50)  NULL,
    [Description] NVARCHAR (MAX) NULL,
    [Status]      NVARCHAR (50)  NULL,
    [RequestDate] DATETIME       DEFAULT (getdate()) NULL,
    [Response]    NVARCHAR (MAX) NULL,
    [StudentName] NVARCHAR (100) DEFAULT ('Unknown') NOT NULL,
    [University]  NVARCHAR (100) NULL,
    [Faculty]     NVARCHAR (100) NULL,
    [Department]  NVARCHAR (100) NULL,
    [Major]       NVARCHAR (100) NULL,
    [Level]       NVARCHAR (50)  NULL,
    [Phone]       NVARCHAR (20)  NULL,
    [Email]       NVARCHAR (100) NULL,
    PRIMARY KEY CLUSTERED ([RequestID] ASC),
    CHECK ([Type]=N'شكوى' OR [Type]=N'طلب'),
    CONSTRAINT [CK_RequestsComplaints_Status] CHECK ([Status]=N'مرفوض' OR [Status]=N'مقبول' OR [Status]=N'قيد المراجعة')
);

CREATE TABLE [dbo].[Rooms] (
    [RoomID]     INT           IDENTITY (1, 1) NOT NULL,
    [RoomNumber] NVARCHAR (50) NOT NULL,
    [BuildingID] INT           NULL,
    [Capacity]   INT           NOT NULL,
    [Status]     NVARCHAR (50) NOT NULL,
    PRIMARY KEY CLUSTERED ([RoomID] ASC),
    FOREIGN KEY ([BuildingID]) REFERENCES [dbo].[Buildings] ([BuildingID]) ON DELETE SET NULL ON UPDATE CASCADE,
    CHECK ([Status]=N'مشغولة' OR [Status]=N'متاحة' OR [Status]=N'تحت الصيانة')
);

CREATE TABLE [dbo].[Students] (
    [StudentID]   INT            IDENTITY (1, 1) NOT NULL,
    [StudentName] NVARCHAR (100) NOT NULL,
    [University]  NVARCHAR (100) NULL,
    [Faculty]     NVARCHAR (100) NULL,
    [Department]  NVARCHAR (100) NULL,
    [Major]       NVARCHAR (100) NULL,
    [Level]       NVARCHAR (50)  NULL,
    [Phone]       NVARCHAR (20)  NULL,
    [Email]       NVARCHAR (100) NULL,
    [Status]      NVARCHAR (50)  NULL,
    [RoomID]      INT            NULL,
    PRIMARY KEY CLUSTERED ([StudentID] ASC),
    FOREIGN KEY ([RoomID]) REFERENCES [dbo].[Rooms] ([RoomID]) ON DELETE SET NULL ON UPDATE CASCADE,
    CHECK ([Status]=N'غادر' OR [Status]=N'قيد الانتظار' OR [Status]=N'مقيم')
);

