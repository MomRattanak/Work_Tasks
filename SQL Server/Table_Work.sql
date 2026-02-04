use Work_tasks;

create table work_activity
(
w_id int primary key identity(1,1),
user_names nvarchar(100),
user_department nvarchar(100),
user_date date,
week_number int,
state_day_work nvarchar(100),
work_type nvarchar(100),
problem_type nvarchar(100),
building_name nvarchar(100),
location_name nvarchar(100),
machine_name nvarchar(100),
machine_number nvarchar(100),
other_location nvarchar(100),
work_description nvarchar(100),
work_solution nvarchar(100),
solve_time float,
work_state nvarchar(100),
insert_date datetime
);