-- Xoá dự án test PJ-20261103140355 và toàn bộ dữ liệu liên quan
SET NOCOUNT ON; SET XACT_ABORT ON; SET QUOTED_IDENTIFIER ON;
DECLARE @id int = (SELECT Id FROM Projects WHERE ProjectCode = 'PJ-20261103140355');
IF @id IS NULL BEGIN PRINT N'Không tìm thấy dự án'; RETURN; END
PRINT N'Xoá dự án Id = ' + CAST(@id AS varchar(20));
BEGIN TRAN;
DELETE FROM ProposalScores WHERE ProposalId IN (SELECT Id FROM ProposalSubmissions WHERE ProjectId=@id);
DELETE FROM ProposalSubmissions WHERE ProjectId=@id;
DELETE FROM ProjectAccessLogs WHERE ProjectId=@id; DELETE FROM SupportRequests WHERE ProjectId=@id;
DELETE FROM ChatConversations WHERE ProjectId=@id; DELETE FROM RFQInvitations WHERE ProjectId=@id;
DELETE FROM RFQRequests WHERE ProjectId=@id; DELETE FROM AcceptanceReports WHERE ProjectId=@id;
DELETE FROM AdvancePaymentConfirmations WHERE ProjectId=@id; DELETE FROM ContractComments WHERE ProjectId=@id;
DELETE FROM EContracts WHERE ProjectId=@id; DELETE FROM ESignDocuments WHERE ProjectId=@id;
DELETE FROM HandoverReports WHERE ProjectId=@id; DELETE FROM ImplementationLogs WHERE ProjectId=@id;
DELETE FROM LegalReviewForms WHERE ProjectId=@id; DELETE FROM LiquidationReports WHERE ProjectId=@id;
DELETE FROM NDAAgreements WHERE ProjectId=@id; DELETE FROM NegotiationForms WHERE ProjectId=@id;
DELETE FROM PilotTestReports WHERE ProjectId=@id; DELETE FROM ProjectContracts WHERE ProjectId=@id;
DELETE FROM TechnicalDocHandovers WHERE ProjectId=@id; DELETE FROM TechTransferRequests WHERE ProjectId=@id;
DELETE FROM TrainingHandovers WHERE ProjectId=@id; DELETE FROM WorkflowTransitionLogs WHERE ProjectId=@id;
DELETE FROM Notifications WHERE ProjectId=@id; DELETE FROM ProjectConsultants WHERE ProjectId=@id;
DELETE FROM ProjectMembers WHERE ProjectId=@id; DELETE FROM ProjectSteps WHERE ProjectId=@id;
DELETE FROM ProjectWorkflowStates WHERE ProjectId=@id; DELETE FROM ProjectStepStates WHERE ProjectId=@id;
DELETE FROM Projects WHERE Id=@id;
PRINT N'Đã xoá xong.';
COMMIT;
