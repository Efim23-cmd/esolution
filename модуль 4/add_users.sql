USE demo;
GO

CREATE TABLE Users (
    id              INT IDENTITY(1,1) PRIMARY KEY,
    login           NVARCHAR(50) NOT NULL UNIQUE,
    password        NVARCHAR(100) NOT NULL,
    role            NVARCHAR(20) NOT NULL DEFAULT N'Пользователь',
    is_blocked      BIT NOT NULL DEFAULT 0,
    failed_attempts INT NOT NULL DEFAULT 0
);
GO

INSERT INTO Users (login, password, role) VALUES
(N'admin', N'qwe123', N'Администратор'),
(N'user',  N'qwe123',  N'Пользователь');
GO
