

select * from [HTTG_PROD].[HTTG_PROD].[dbo].[POST_WIN_Certs_V] 

alter table tblPhuongTien_Cert add  TankCode varchar(100)
 ---===
 update cc set-- cc.SoTichke =  cc1.ticket_number,
	cc.SDA_Amount = cc1.sda_tank
	from   tblPhuongTien_Cert cc, [HTTG_PROD].[HTTG_PROD].[dbo].[POST_WIN_Certs_V]  cc1
	where 
		 convert(int, cc.CertNo )= cc1.id and cc.NgayXuat = cc1.ticket_date 

		 select * from tblPhuongtien_cert  where sobon is not null
--======Bon xuat
  update k1 set k1.sobon =k2.bexuat, k1.KhoXuat = left(k2.BeXuat,1), TankCode = k2.BeXuat  from  tblPhuongtien_cert k1,
(select oo1.SoTichKe , oo1.NgayTichKe, oo.BeXuat from tbllenhxuat_hanghoae5 oo, (select distinct SoLenh, SoTichke,ngaytichke from  tblTichke) oo1 where oo.SoLenh = oo1.SoLenh )
	k2  where k1.SoTichKe = k2.SoTichKe  and k1.NgayXuat   = k2.NgayTichKe
		

