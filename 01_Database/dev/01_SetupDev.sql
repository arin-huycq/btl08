:On Error exit
SET ANSI_NULLS, ANSI_PADDING, ANSI_WARNINGS, ARITHABORT, CONCAT_NULL_YIELDS_NULL, QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
GO
:r 01_Database/common/01_Create_Tables.sql
:r 01_Database/quan-ly-hoc-sinh/01_StoredProcedures.sql
:r 01_Database/quan-ly-mon-hoc/01_StoredProcedures.sql
:r 01_Database/quan-ly-cau-hoi/01_StoredProcedures.sql
:r 01_Database/bao-cao-thong-ke/01_StoredProcedures.sql
:r 01_Database/lam-bai-thi/01_StoredProcedures.sql
:r 01_Database/common/02_StoredProcedures.sql
:r 01_Database/dev/02_TestData.sql
