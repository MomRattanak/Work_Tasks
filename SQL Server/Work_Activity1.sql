use Work_tasks;

CREATE TABLE state_of_work_date (
    s_id INT PRIMARY KEY IDENTITY(1,1),
    s_state_date NVARCHAR(100)
);

CREATE TABLE type_of_work
(
t_id int primary key identity(1,1),
t_type_work nvarchar(100)
);

CREATE TABLE type_of_problem
(
tp_id int primary key identity(1,1),
tp_type_problem nvarchar(100)
);

CREATE TABLE building_name
(
b_id int primary key identity(1,1),
b_building_name nvarchar(100)
);

CREATE TABLE location_name
(
l_id int primary key identity(1,1),
l_location_name nvarchar(100)
);

CREATE TABLE state_of_work
(
sw_id int primary key identity(1,1),
sw_state_of_work nvarchar(100)
);