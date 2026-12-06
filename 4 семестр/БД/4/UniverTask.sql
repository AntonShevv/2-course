use UNIVER;
--1
select * from AUDITORIUM
select * from AUDITORIUM_TYPE

select AUDITORIUM.AUDITORIUM, AUDITORIUM_TYPE.AUDITORIUM_TYPENAME
from AUDITORIUM inner join AUDITORIUM_TYPE
on AUDITORIUM.AUDITORIUM_TYPE = AUDITORIUM_TYPE.AUDITORIUM_TYPE


--2
select AUDITORIUM.AUDITORIUM, AUDITORIUM_TYPE.AUDITORIUM_TYPENAME
from AUDITORIUM inner join AUDITORIUM_TYPE
on AUDITORIUM.AUDITORIUM_TYPE = AUDITORIUM_TYPE.AUDITORIUM_TYPE
and AUDITORIUM_TYPE.AUDITORIUM_TYPENAME like '%компьютер%'

--3
select  STUDENT.NAME, SUBJECT.SUBJECT_NAME, PULPIT.PULPIT_NAME, FACULTY.FACULTY_NAME, PROFESSION.PROFESSION_NAME, 
case
when(PROGRESS.NOTE = 6) then 'шесть'
when(PROGRESS.NOTE = 7) then 'семь'
when(PROGRESS.NOTE = 8) then 'восемь'
else 'ниже шести'
end as Оценки

from PROGRESS
inner join STUDENT on PROGRESS.IDSTUDENT = STUDENT.IDSTUDENT 
inner join SUBJECT on PROGRESS.SUBJECT = SUBJECT.SUBJECT
inner join GROUPS on STUDENT.IDGROUP = GROUPS.IDGROUP
inner join PULPIT on SUBJECT.PULPIT = PULPIT.PULPIT
inner join FACULTY on PULPIT.FACULTY = FACULTY.FACULTY
inner join PROFESSION on GROUPS.PROFESSION = PROFESSION.PROFESSION

where PROGRESS.NOTE between 6 and 8
order by PROGRESS.NOTE desc

--4
select * from PULPIT
select * from TEACHER

select PULPIT.PULPIT_NAME,isnull(TEACHER.TEACHER_NAME,'***')[Преподаватель]
from PULPIT left outer join TEACHER
on PULPIT.PULPIT = TEACHER.PULPIT

--5
drop table ONE
drop table TWO
create table ONE( id int primary key, valuee nvarchar(20));
insert into ONE(id,valuee)
values(1,'a'),(2,'b'), (3, 'c');

create table TWO( id int primary key, valuee nvarchar(20));
insert into TWO(id,valuee)
values(4,'a'),(5,'e'), (6, 'f');

select ONE.*
from ONE full outer join TWO
on ONE.id = TWO.id
where TWO.id is null;

select TWO. *
from ONE full outer join TWO
on ONE.id = TWO.id
where ONE.id is null;

select *
from ONE full outer join TWO
on ONE.id = TWO.id
where ONE.id is not null or TWO.id is not null;

-- 6
select AUDITORIUM.AUDITORIUM, AUDITORIUM_TYPE.AUDITORIUM_TYPENAME
from AUDITORIUM cross join AUDITORIUM_TYPE
where AUDITORIUM.AUDITORIUM_TYPE = AUDITORIUM_TYPE.AUDITORIUM_TYPE