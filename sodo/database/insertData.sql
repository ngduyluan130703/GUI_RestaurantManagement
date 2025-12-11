--INSERT CUSTOMER
exec insertCustomer '0358476845', N'Nguyễn Duy Luân', 'nguyenduyluan123@gmail.com'
exec insertCustomer '0123456789', N'Nguyễn Tấn Hữu Danh',  'danh123@gmail.com'
exec insertCustomer '9876543210', N'Trương Đặng Minh Tân',  'tan123@gmail.com'
exec insertCustomer '0358456845', N'Jubilee',  'jubileech@gmail.com'

--INSERT EMPLOYEE
exec insertEmployee N'Nguyễn Văn A', N'Đường A Thành Phố B', '2514639870', '1999-12-01',N'Wait Staff','123'
exec insertEmployee N'Nguyễn Văn B', N'Đường B Thành Phố B', '3514639870', '1998-12-01',N'Wait Staff','123'
exec insertEmployee N'Nguyễn Văn C', N'Đường C Thành Phố B', '4514639870', '1997-12-01',N'Wait Staff','123'
exec insertEmployee N'Nguyễn Văn D', N'Đường D Thành Phố B', '5514639870', '2000-12-01',N'Wait Staff','123'
exec insertEmployee N'Nguyễn Duy Luân', N'TPHCM', '0358476845', '2003-07-13',N'Admin','admin'

--INSERT DISH
exec insertDish 'Beef', null, null, 30000
exec insertDish 'Pork', null, null, 30000
exec insertDish 'Chicken', null, null, 30000
exec insertDish 'Noodles', null, null, 10000
exec insertDish 'Coke', null, null, 15000
exec insertDish 'Salmon', null, null, 50000

--INSERT MENU
exec insertMenu N'Menu A', 'Sea food menu, very delicious', 160000,null
exec insertMenu N'Menu B', 'Super MEATY menu, very delicious', 220000,null

--INSERT MENU DETAILS
exec insertMenuDetails 'MNU00000002', 'DIH00000001'
exec insertMenuDetails 'MNU00000002', 'DIH00000002'
exec insertMenuDetails 'MNU00000002', 'DIH00000003'
exec insertMenuDetails 'MNU00000002', 'DIH00000004'
exec insertMenuDetails 'MNU00000002', 'DIH00000005'
exec insertMenuDetails 'MNU00000001', 'DIH00000001'
exec insertMenuDetails 'MNU00000001', 'DIH00000002'
exec insertMenuDetails 'MNU00000001', 'DIH00000003'
exec insertMenuDetails 'MNU00000001', 'DIH00000004'
exec insertMenuDetails 'MNU00000001', 'DIH00000005'
exec insertMenuDetails 'MNU00000001', 'DIH00000006'

--INSERT TAG
exec insertTag 'Near food counter'
exec insertTag 'Near entrance'
exec insertTag 'Near AC'
exec insertTag 'Far from AC'
exec insertTag 'Near drink counter'

--INSERT TABLE
exec insertTable 'BAN01', 4
exec insertTable 'BAN02', 4
exec insertTable 'BAN03', 6
exec insertTable 'BAN04', 6

--INSERT TABLE DETAILS
exec insertTableDetails 'BAN01', 'TAG00000001'
exec insertTableDetails 'BAN01', 'TAG00000002'
exec insertTableDetails 'BAN01', 'TAG00000004'


--INSERT RESERVATION
exec insertReservation '0358476845', 2, 'I want a table near the window', '2024-10-25 14:30:15'

--INSERT DAILY REVENUE REPORT
--INSERT RECEIPT
--INSERT RECEIPT DETAILS