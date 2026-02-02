create table Staff
(
StaffID varchar (10)not null primary key,
RealName varchar(30) not null,
AccountName varchar(30) not null,
Password varchar(30) not null,
Email varchar(30) not null,
PhoneNumber varchar(30) not null,
Address varchar(30) not null
)
select * from  Fitness_User   
create table Fitness_User 
(
UserID varchar (10)not null primary key,
RealName varchar(30) not null,
AccountName varchar(30) not null,
Password varchar(30) not null,
Email varchar(30) not null,
PhoneNumber varchar(30) not null
)
Create table Activity
(
AtivityID varchar (10)not null primary key,
ActivityName varchar(30) not null,
Metric1 varchar(30) not null,
Metric2 varchar(30) not null,
Metric3 varchar(30) not null,
)
Create table Goal
(GoalID varchar(30) not null primary key,
TotalCalorieBurn int,
GoalStatus varchar (30),
UserID varchar (10) not null,
AtivityID varchar (10) not null,
Goal int not null,
Date varchar (30) not null,
Foreign key (UserID) References Fitness_User(UserID),
Foreign Key (AtivityID) References Activity (AtivityID),
)
drop table Activity
Select * from Activity
