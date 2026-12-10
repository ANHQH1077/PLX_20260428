-- ================================================
-- Template generated from Template Explorer using:
-- Create Procedure (New Menu).SQL
--
-- Use the Specify Values for Template Parameters 
-- command (Ctrl-Shift-M) to fill in the parameter 
-- values below.
--
-- This block of comments will not be included in
-- the definition of the procedure.
-- ================================================
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		<Author,,Name>
-- Create date: <Create Date,,>
-- Description:	<Description,,>
-- =============================================
create PROCEDURE FPT_XoaBienBanMau (@p_SoTichKe varchar(50), @p_NgayTichKe varchar(20), @p_SoBienBan varchar(20), @p_User varchar(200))	
AS
BEGIN
	
	INSERT INTO [dbo].[tblBienBanMau_Huy]
			   ([ID]
			   ,[SoTichKe]
			   ,[SoBienBan]
			   ,[NgayTichKe]
			   ,[MaPhuongTien]
			   ,[MaKhachHang]
			   ,[TenKhachHang]
			   ,[MaHangHoa]
			   ,[TenHangHoa]
			   ,[SoNiem]
			   ,[SoNiem1]
			   ,[SoNiemHNTT]
			   ,[BeXuat]
			   ,[CrDate]
			   ,[CrUser]
			   ,[LoaiVC]
			   ,[Client]
			   ,[CancelDate]
			   ,[CancelUser])
    select [ID]
           ,[SoTichKe]
           ,[SoBienBan]
           ,[NgayTichKe]
           ,[MaPhuongTien]
           ,[MaKhachHang]
           ,[TenKhachHang]
           ,[MaHangHoa]
           ,[TenHangHoa]
           ,[SoNiem]
           ,[SoNiem1]
           ,[SoNiemHNTT]
           ,[BeXuat]
           ,[CrDate]
           ,[CrUser]
           ,[LoaiVC]
           ,[Client]
           ,getdate()[CancelDate]
           ,@p_User [CancelUser] from  [dbo].[tblBienBanMau] where [SoBienBan]  =@p_SoBienBan  and SoTichKe = @p_SoTichKe 
			  and NgayTichKe = @p_NgayTichKe 
	delete from  [dbo].[tblBienBanMau] where [SoBienBan]  =@p_SoBienBan  and SoTichKe = @p_SoTichKe 
			  and NgayTichKe = @p_NgayTichKe 

END

