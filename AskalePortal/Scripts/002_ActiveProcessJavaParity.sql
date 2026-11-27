IF COL_LENGTH('dbo.ActiveProcess', 'guncelSnlmt') IS NULL
BEGIN
    ALTER TABLE dbo.ActiveProcess
    ADD guncelSnlmt FLOAT NOT NULL
        CONSTRAINT DF_ActiveProcess_guncelSnlmt DEFAULT ((0));
END;
