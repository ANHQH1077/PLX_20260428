
create view tblBienBanMau_QL_V as

SELECT 
		distinct
      [SoTichKe]
      ,[SoBienBan]
      ,[NgayTichKe]
      ,[MaPhuongTien]
      ,[MaKhachHang]
      ,[TenKhachHang]           
      ,[LoaiVC]
  FROM [dbo].[tblBienBanMau] a 


  