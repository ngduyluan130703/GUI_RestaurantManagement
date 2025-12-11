
go
--INSERT Dish
create proc insertDish
(
	@_name nvarchar(11),
	@_image1 varbinary(MAX),
	@_image2 varbinary(MAX),
	@price float
)
as
	begin
	insert into Dish
	values ('DIH' + right('00000000' + cast(next value for id_dish as varchar(8)),8),@_name,@_image1,@_image2,@price)
	end;
go
--INSERT Menu
create proc insertMenu
(
	@name nvarchar(30),
	@_description nvarchar(MAX),
	@price float,
	@_image varbinary(MAX)
)
as
	begin
	insert into Menu
	values ('MNU' + right('00000000' + cast(next value for id_menu as varchar(8)),8), @name, @_description, @price,@_image)
	end;

go
--INSERT Menu Details
create proc insertMenuDetails
(
	@id_menu varchar(11),
	@id_dish varchar(11)
)
as
	begin
	insert into Menu_details
	values (@id_menu,@id_dish)
	end;

go
--INSERT Tag
create proc insertTag
(
	@_name varchar(30)
)
as
	begin
	insert into Tag
	values ('TAG' + right('00000000' + cast(next value for id_tag as varchar(8)),8),@_name)
	end;

go
--INSERT Table
create proc insertTable
(
	@id_table varchar(11),
	@noseats int
)
as
	begin
	insert into _Table
	values (@id_table, @noseats, 'TRUE')
	end;

go
--INSERT Table details
create proc insertTableDetails
(
	@id_table varchar(11),
	@id_tag varchar(11)
)
as
	begin
	insert into Table_details
	values (@id_table, @id_tag)
	end;
--INSERT Customer
go
create proc insertCustomer
(
	@phone_number nvarchar(30),
	@fname nvarchar(30),
	@email nvarchar(100)
)
as
	begin
	insert into Customer
	values (@phone_number, @fname, @email)
	end;

go
--INSERT Employee
create proc insertEmployee
(
	@fname nvarchar(50),
	@_address nvarchar(200),
	@phone_number nvarchar(30),
	@dob date,
	@_role nvarchar(30),
	@_password nvarchar(50)
)
as
	begin
	insert into Employee
	values ('EMP' + right('00000000' + cast(next value for id_employee as varchar(8)),8),@fname,@_address,@phone_number,@dob,@_role,@_password)
	end;

go
--INSERT Daily Revenue Report
create proc insertDailyRevenueReport
(
	@id_employee varchar(11),
	@total float
)
as
	begin
	insert into Daily_revenue_report
	values ('DRR' + right('00000000' + cast(next value for id_drr as varchar(8)),8),@id_employee,GETDATE(),@total)
	end;


go
--INSERT Reservation
create proc insertReservation
(
	@phone_number nvarchar(30),
	@nopeople int,
	@_description nvarchar(500),
	@checkIn_datetime datetime
)
as
	begin
	insert into Reservation
	values ('RES' + right('00000000' + cast(next value for id_reservation as varchar(8)),8),@phone_number, @nopeople, @_description, @checkIn_datetime,GETDATE(),N'Waiting')
	end;

go
--INSERT Reservation details
create proc insertReservationDetails
(
	@id_reservation varchar(11),
	@id_table varchar(11)
)
as
	begin
	insert into Reservation_details
	values (@id_reservation, @id_table)
	end;

go
--INSERT Receipt
create proc insertReceipt
(
	@phone_number varchar(30),
	@id_employee varchar(11),
	@id_menu varchar(11),
	@total float,
	@payment nvarchar(50),
	@nopeople int
)
as
	begin
	insert into Receipt
	values ('REC' + right('00000000' + cast(next value for id_receipt as varchar(8)),8),@phone_number,@id_employee, @id_menu, GETDATE(), @total, @payment, @nopeople, null)
	end;

go
--INSERT Receit Details
create proc insertReceiptDetails
(
	@id_receipt varchar(11),
	@id_table varchar(11)
)
as
	begin
	insert into Receipt_details
	values (@id_receipt,@id_table)
	end;

go
--INSERT Side Dishes
create proc insertSideDishes
(
	@id_receipt varchar(11),
	@id_dish varchar(11),
	@number int
)
as
	begin
	insert into Side_dishes
	values (@id_receipt, @id_dish, @number)
	end;

go
--INSERT Question
create proc insertQuestion
(
	@id_question varchar(11),
	@question nvarchar(100)
)
as
	begin
	insert into Question
	values (@id_question, @question)
	end;

go
--INSERT Feedback_details
create proc insertFeedbackDetails
(
	@id_receipt varchar(11),
	@id_question nvarchar(11),
	@answer nvarchar(100)
)
as
	begin
	insert into Feedback_details
	values (@id_receipt, @id_question, @answer)
	end;