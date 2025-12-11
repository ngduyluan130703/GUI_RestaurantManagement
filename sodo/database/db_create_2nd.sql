--create database Buffet_Restaurant_Management

create table Dish
(
	id_dish varchar(11) primary key clustered,
	_name nvarchar(50),
	_image1 varbinary(MAX),
	_image2 varbinary(MAX),
	price float
)
create table Menu
(
	id_menu varchar(11) primary key clustered,
	_name nvarchar(50),
	_description nvarchar(MAX),
	price float,
	_image varbinary(MAX)
)
create table Menu_details --list of dishes
(
	id_menu varchar(11),
	id_dish varchar(11),
	constraint fk_menuDetails_menu foreign key (id_menu) references Menu(id_menu),
	constraint fk_menuDetails_dish foreign key (id_dish) references Dish(id_dish),
	constraint pk_menuDetails primary key (id_menu, id_dish)
)

create table Tag
(
	id_tag varchar(11) primary key clustered,
	_name nvarchar(30)
)
create table _Table
(
	id_table varchar(11) primary key clustered,
	noseats int,
	_status bit
)
create table Table_details
(
	id_table varchar(11),
	id_tag varchar(11),
	constraint fk_tableDetails_table foreign key (id_table) references _Table(id_table),
	constraint fk_tableDetails_tag foreign key (id_tag) references Tag(id_tag),
	constraint pk_tableDetails primary key (id_table, id_tag)
)


create table Customer
(
	phone_number nvarchar(30) primary key clustered,
	fname nvarchar(30) not null,
	email nvarchar(100)
)

create table Employee
(
	id_employee varchar(11) not null primary key clustered,
	fname nvarchar(50) not null,
	_address nvarchar(200) not null,
	phone_number nvarchar(30) not null,
	dob date not null,
	_role nvarchar(30) not null,
	_password nvarchar(50),
	constraint check_role check (_role in (N'Manager', N'Admin', 'Wait Staff'))
)
create table Daily_revenue_report
(
	id_drr varchar(11) not null primary key clustered,
	creation_date date not null,
	total_money float not null,
	total_number_of_receipt int not null,
	total_number_of_customer int not null
)

create table Reservation
(
	id_reservation varchar(11) not null primary key clustered,
	phone_number nvarchar(30),
	nopeople int,
	_description nvarchar(500) not null,
	checkIn_datetime datetime not null,
	sent_date date not null,
	_status nvarchar(30),
	constraint fk_customer_reservation foreign key (phone_number) references Customer(phone_number),
	constraint check_status check (_status in (N'Waiting', N'Canceled', 'Confirmed'))
)
create table Reservation_details --list of tables
(
	id_reservation varchar(11),
	id_table varchar(11),
	constraint fk_resDetails_table foreign key (id_table) references _Table(id_table),
	constraint fk_resDetails_res foreign key (id_reservation) references Reservation(id_reservation),
	constraint pk_resDetails primary key (id_reservation, id_table)
)

create table Receipt
(
	id_receipt varchar(11) not null primary key clustered,
	phone_number nvarchar(30),
	id_employee varchar(11),
	id_menu varchar(11),
	_datetime datetime not null,
	total float,
	payment nvarchar(50),
	nopeople int,
	id_reservation varchar(11),
	constraint fk_receipt_reservation foreign key (id_reservation) references Reservation(id_reservation),
	constraint fk_receipt_customer foreign key (phone_number) references Customer(phone_number),
	constraint fk_receipt_employee foreign key (id_employee) references Employee(id_employee),
	constraint fk_receipt_menu foreign key (id_menu) references Menu(id_menu),
	constraint check_payment check (payment in (N'Cash', N'Card', N'Banking'))
)
create table Receipt_details --list of tables
(
	id_receipt varchar(11),
	id_table varchar(11),
	constraint fk_receiptDetails_table foreign key (id_table) references _Table(id_table),
	constraint fk_receiptDetails_receipt foreign key (id_receipt) references Receipt(id_receipt),
	constraint pk_receiptDetails primary key (id_receipt, id_table)
)
create table Side_dishes --list of side dishes
(
	id_receipt varchar(11),
	id_dish varchar(11),
	number int,
	constraint fk_sidedishes_table foreign key (id_dish) references Dish(id_dish),
	constraint fk_sidedishes_receipt foreign key (id_receipt) references Receipt(id_receipt),
	constraint pk_sidedishes primary key (id_receipt, id_dish)
)