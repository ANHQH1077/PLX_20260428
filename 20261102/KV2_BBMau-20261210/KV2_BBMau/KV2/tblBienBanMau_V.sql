

create view tblBienBanMau_V as

SELECT 
		[ID]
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
      ,[LoaiVC],a.Client, 'N' as CHECKUPD
  FROM [dbo].[tblBienBanMau] a 


  