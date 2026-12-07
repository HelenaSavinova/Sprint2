-- SQLite schema and sample data based on the supplied ER diagram.
-- Run this script against a development/test database.
-- It drops and recreates the three tables.

PRAGMA foreign_keys = ON;

BEGIN TRANSACTION;

-- Drop child table before its referenced tables.
DROP TABLE IF EXISTS tblSparePartPreset;
DROP TABLE IF EXISTS tblDataVersion;
DROP TABLE IF EXISTS tblDeviceType;
DROP TABLE IF EXISTS init;



-- =========================================================
-- 1. Tables
-- =========================================================

CREATE TABLE tblDataVersion
(
    DataVerId        INTEGER PRIMARY KEY AUTOINCREMENT,
    DeviceType       TEXT NOT NULL,
    Description      TEXT NULL,
    DateCreated      TEXT NULL,
    DataVersionType  INTEGER NOT NULL,
    ReleaseStateId   INTEGER NOT NULL
);

CREATE TABLE tblDeviceType
(
    Id                INTEGER PRIMARY KEY AUTOINCREMENT,
    DeviceTypeSource  INTEGER NOT NULL,
    Name              TEXT NOT NULL UNIQUE
);

CREATE TABLE tblSparePartPreset
(
    ID             INTEGER PRIMARY KEY AUTOINCREMENT,
    Name           TEXT NOT NULL,
    Slots          TEXT NOT NULL,
    DateCreated    TEXT NOT NULL,
    CreateID       TEXT NOT NULL,
    DataVersion    INTEGER NULL,
    HvDataVersion  INTEGER NULL,
    DeviceType     INTEGER NOT NULL,

    FOREIGN KEY (DataVersion)
        REFERENCES tblDataVersion (DataVerId)
        ON DELETE SET NULL,

    FOREIGN KEY (HvDataVersion)
        REFERENCES tblDataVersion (DataVerId)
        ON DELETE SET NULL,

    FOREIGN KEY (DeviceType)
        REFERENCES tblDeviceType (Id)
);

CREATE INDEX IX_tblSparePartPreset_DataVersion
    ON tblSparePartPreset (DataVersion);

CREATE INDEX IX_tblSparePartPreset_HvDataVersion
    ON tblSparePartPreset (HvDataVersion);

CREATE INDEX IX_tblSparePartPreset_DeviceType
    ON tblSparePartPreset (DeviceType);

-- =========================================================
-- 2. Device types
-- =========================================================

INSERT INTO tblDeviceType (DeviceTypeSource, Name)
VALUES
    (1, 'CMC 500'),
    (1, 'UHH'),
    (1, 'UHX'),
    (1, 'USX'),
    (1, 'VHX');

-- =========================================================
-- 3. Source data
--    The 3rd and 4th input columns are interpreted as the
--    DataVersion and HvDataVersion descriptions respectively.
-- =========================================================

CREATE TEMP TABLE PresetSeed
(
    Name                     TEXT NOT NULL,
    Slots                    TEXT NOT NULL,
    DataVersionDescription   TEXT NULL,
    HvDataVersionDescription TEXT NULL,
    DeviceTypeName           TEXT NOT NULL
);

INSERT INTO PresetSeed
    (Name, Slots, DataVersionDescription, HvDataVersionDescription, DeviceTypeName)
VALUES
    ('HV PE 2Amps', 'CMC500_FP(3AD); THR1SUP(INIT); THRICA_M(INIT); THR1CVA_M(U_4V4I); THR1FAN', NULL, 'CMC 500 HV and PE Test (2 Amps + DC IN)', 'CMC 500'),
    ('HV PE 3/CMC500_FP MultConfiNOK', 'CMC500_FP(INIT;3AD_DEV); THR1SUP(INIT); THRICA_M(NIT); THRICVA_M(U_4V4I); THR1...', NULL, 'CMC 500 HV and PE Test (3 Amps + DC IN)', 'CMC 500'),
    ('HV PE 3/CMC500 FP MultiConfiOK', 'CMC500_FP(3AD;3AD_DEV); THR1SUP(INIT); THR1CA_M(INIT); THR1CVA_M(U_4V4I); THR1...', NULL, 'CMC 500 HV and PE Test (3 Amps + DC IN)', 'CMC 500'),
    ('HV PE 3/CMC500_FP NoConfig', 'CMC500_FP; THR1SUP; THR1FAN; THR1CVA_M (U_4V4I); THR1CA_M [1]; THR1CA_M [2]', NULL, 'CMC 500 HV and PE Test (3 Amps + DC IN)', 'CMC 500'),
    ('HV PE 3/One Invalid Slot', 'THR1SUP(INIT); CMC_NOE', NULL, 'CMC 500 HV and PE Test (3 Amps + DC IN)', 'CMC 500'),
    ('HV PE 3/Test Delete Behavior', 'CMC500_FP(3AD); THR1SUP(INIT): THR1CA_M(INIT); THR1CVA_M(U_4V41); THR1 FAN', NULL, 'CMC 500 HV and PE Test (3 Amps + DC IN)', 'CMC 500'),
    ('HV PE 3Amps', 'CMC500_FP(3AD); THR1SUP(INIT); THR1CA_M(INIT); THR1CVA_M(U_4V4I); THR1FAN', NULL, 'CMC 500 HV and PE Test (3 Amps + DC IN)', 'CMC 500'),
    ('No DV linked/No CMC500 FP Slot', 'THR1SUP(INIT; 3AD); THRICA_M(INIT); THR1CVA_M(U_4V4I); THR1FAN', NULL, 'CMC 500 HV and PE Test (3 Amps + DC IN)', 'CMC 500'),
    ('Preset Without Data Version', 'CMC500_FP(3AD); THR1SUP(INIT; 3AD); THR1CA_M(INIT); THR1CVA_M(U_4V41); THR1FAN', NULL, NULL, 'CMC 500'),
    ('UHH/CMC500_FP NoConfig', 'CMC500_FP; THR1SUP; THR1FAN; THR1CVA_M (U_4V41); THR1CA_M [1]; THR1CA_M [2]', 'CMC 500 UnitTest - UHH CMC 500 Unit Test - UHX', NULL, 'UHH'),
    ('UHX', 'CMC500_FP(3AD); THR1SUP(INIT); THRICA_M(INIT); THRICVA_M(U_4V41); THR1FAN', 'CMC 500 UnitTest - UHX-3ADS', NULL, 'UHX'),
    ('UHX-3ADS', 'CMC500_FP(3AD); THR1SUP(INIT); THR1CA_M(INIT); THR1CVA_M(U_4V4I); THR1FAN', 'CMC 500 Unit est - UHX-3ADS - without AMPLIFIERS', NULL, 'UHX'),
    ('UHX-3ADS - without AMPLIFIERS', 'CMC500_FP(3AD); THR1SUP(INIT): THRICA_MINIT); THR1CVA_M(U_4V41); THR1FAN', 'CMC 500 Unit est - UHX-3ADS - without AMPLIFIERS', NULL, 'UHX'),
    ('UHX-3ADS & HV PE 3Amps/BothDVs', 'CMC500_FP(3AD); THR1SUP(INIT); THR1CA_M(INIT); THR1CVA_M(U_4V4I); THR1FAN', 'CMC 500 UnitTest - UHX-3ADS', 'CMC 500 HV and PE Test (3 Amps + DC IN)', 'UHX'),
    ('UHX-3ADS/CMC500_FP MulConfiNOK', 'CMC500_FP(INIT; 3AD_DEV); THR1SUP(INIT); THR1CA_M(INIT); THR1CVA_M(U_4V4I); THR...', 'CMC 500 UnitTest - UHX-3ADS', NULL, 'UHX'),
    ('UHX-3ADS/CMC500_FP MultConfiOK', 'CMC500_FP(3AD; 3AD_DEV); THR1SUP(INIT); THRICA_M(INIT); THR1CVA_M(U_4V4I); THR...', 'CMC 500 UnitTest - UHX-3ADS', NULL, 'UHX'),
    ('UHX-3ADS/CMC500_FP NoConfig', 'CMC500_FP; THR1SUP(INIT); THR1CA_M(INIT); THR1CVA_M(U_4V41); THR1FAN', 'CMC 500 UnitTest - UHX-3ADS', NULL, 'UHX'),
    ('UHX-3ADS/MultiConfig+EmptyConf', 'CMC500_FP(3AD); THR1SUP(:INIT); THRICA_M(INIT); THR1CVA_M(U_4V41); THR1 FANG)', 'CMC 500 UnitTest - UHX-3ADS', NULL, 'UHX'),
    ('UHX-3ADS/Multiple', 'CMC500_FP(3AD; 3BD; 3BX; 3AX); THR1SUP(INIT); THRICA_M(INIT); THRICVA_M(U_4V4I);...', 'CMC 500 UnitTest - UHX-3ADS', NULL, 'UHX'),
    ('UHX-3ADS/One Invalid Slot', 'THR1SUP(INIT); CMC NOE', 'CMC 500 UnitTest - UHX-3ADS', NULL, 'UHX'),
    ('UHX-3ADS/Test Delete Behavior', 'CMC500_FP(3AD); THR1SUP(INIT): THRICA_M(INIT); THRICVA_M(U_4V41); THR1FAN', 'CMC 500 UnitTest - UHX-3ADS', NULL, 'UHX'),
    ('USX/CMC500_FP (3AD_DEV)', 'CMC500_FP(3AD_DEV); THR1SUP; THR1FAN; THR1CVA_M (U_4V41) [1]; THR1CVA_M (S_3V...', 'CMC 500 UnitTest - USH', NULL, 'USX'),
    ('VHX', 'CMC500_FP(3AD); THR1SUP; THR1FAN; THR1CVA_M (V_4V4I); THR1CA_M', 'CMC 500 UnitTest - VHX', NULL, 'VHX');

-- =========================================================
-- 4. Data versions
--    Insert each distinct non-empty description once.
--    Mock values: DataVersionType = 1, ReleaseStateId = 1.
-- =========================================================

INSERT INTO tblDataVersion
    (DeviceType, Description, DateCreated, DataVersionType, ReleaseStateId)
SELECT
    'CMC500',
    descriptions.Description,
    datetime('now'),
    1,
    1
FROM
(
    SELECT DataVersionDescription AS Description
    FROM PresetSeed
    WHERE DataVersionDescription IS NOT NULL

    UNION

    SELECT HvDataVersionDescription AS Description
    FROM PresetSeed
    WHERE HvDataVersionDescription IS NOT NULL
) AS descriptions;

-- =========================================================
-- 5. Presets and foreign-key links
-- =========================================================

INSERT INTO tblSparePartPreset
    (Name, Slots, DateCreated, CreateID, DataVersion, HvDataVersion, DeviceType)
SELECT
    seed.Name,
    seed.Slots,
    datetime('now', printf('-%d days', seed.SeedRowNumber)),
    'demo',
    dv.DataVerId,
    hv.DataVerId,
    dt.Id
FROM
(
    SELECT
        Name,
        Slots,
        DataVersionDescription,
        HvDataVersionDescription,
        DeviceTypeName,
        ROW_NUMBER() OVER (ORDER BY rowid) AS SeedRowNumber
    FROM PresetSeed
) AS seed
INNER JOIN tblDeviceType AS dt
    ON dt.Name = seed.DeviceTypeName
LEFT JOIN tblDataVersion AS dv
    ON dv.Description = seed.DataVersionDescription
LEFT JOIN tblDataVersion AS hv
    ON hv.Description = seed.HvDataVersionDescription;

DROP TABLE PresetSeed;

COMMIT;

-- =========================================================
-- 6. Verify data and relationships
-- =========================================================

SELECT
    p.ID,
    p.Name,
    p.Slots,
    p.CreateID,
    dt.Name AS DeviceTypeName,
    p.DataVersion,
    dv.Description AS DataVersionDescription,
    p.HvDataVersion,
    hv.Description AS HvDataVersionDescription,
    p.DateCreated
FROM tblSparePartPreset AS p
JOIN tblDeviceType AS dt
    ON dt.Id = p.DeviceType
LEFT JOIN tblDataVersion AS dv
    ON dv.DataVerId = p.DataVersion
LEFT JOIN tblDataVersion AS hv
    ON hv.DataVerId = p.HvDataVersion
ORDER BY p.ID;

SELECT 'tblDeviceType' AS TableName, COUNT(*) AS RowCount
FROM tblDeviceType
UNION ALL
SELECT 'tblDataVersion', COUNT(*)
FROM tblDataVersion
UNION ALL
SELECT 'tblSparePartPreset', COUNT(*)
FROM tblSparePartPreset;

-- Expected preset count: 23
-- Check foreign-key consistency:
PRAGMA foreign_key_check;
