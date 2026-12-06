--1
use UNIVER;
select AUDITORIUM.AUDITORIUM_TYPE,
max(AUDITORIUM.AUDITORIUM_CAPACITY) [Максимальная вместимость],
min(AUDITORIUM.AUDITORIUM_CAPACITY) [Минимальная вместимость],
avg(AUDITORIUM.AUDITORIUM_CAPACITY)[Средняя вместимость],
sum(AUDITORIUM.AUDITORIUM_CAPACITY)[Сумма вместимостей],
count(*) [Количество аудиторий]
from AUDITORIUM inner join AUDITORIUM_TYPE
on AUDITORIUM.AUDITORIUM_TYPE = AUDITORIUM_TYPE.AUDITORIUM_TYPE
group by AUDITORIUM.AUDITORIUM_TYPE;

--2

select *
from(select case 
when NOTE between 1 and 2 then '1-2'
when NOTE between 3 and 4 then '3-4'
when NOTE between 5 and 6 then '5-6'
when NOTE between 7 and 9 then '7-9'
else '10'
end[Оценки], count(*)[Количество]
from PROGRESS group by case
when NOTE between 1 and 2 then '1-2'
when NOTE between 3 and 4 then '3-4'
when NOTE between 5 and 6 then '5-6'
when NOTE between 7 and 9 then '7-9'
else '10'
end) as T
order by case[Оценки]
when '1-2'then 4
when '3-4' then 3
when '5-6' then 2
when '7-9' then 1
else 0
end

--3
select (2014 - GROUPS.YEAR_FIRST)[Курс], GROUPS.PROFESSION, FACULTY.FACULTY_NAME,
round(avg(cast(PROGRESS.NOTE as float (4))),2)[AVG_NOTE]
from FACULTY inner join GROUPS
on FACULTY.FACULTY = GROUPS.FACULTY
inner join STUDENT on STUDENT.IDGROUP = GROUPS.IDGROUP
inner join PROGRESS on PROGRESS.IDSTUDENT = STUDENT.IDSTUDENT
group by GROUPS.YEAR_FIRST, GROUPS.PROFESSION, FACULTY.FACULTY_NAME
order by AVG_NOTE desc

select (2014 - GROUPS.YEAR_FIRST)[COURSE], GROUPS.PROFESSION, FACULTY.FACULTY_NAME,
round(avg(cast(PROGRESS.NOTE as float (4))),2)[AVG_NOTE]
from FACULTY inner join GROUPS
on FACULTY.FACULTY = GROUPS.FACULTY
inner join STUDENT on STUDENT.IDGROUP = GROUPS.IDGROUP
inner join PROGRESS on PROGRESS.IDSTUDENT = STUDENT.IDSTUDENT
where PROGRESS.SUBJECT = 'БД' or PROGRESS.SUBJECT = 'ОАиП'
group by GROUPS.YEAR_FIRST, GROUPS.PROFESSION, FACULTY.FACULTY_NAME
order by AVG_NOTE desc

--4
select FACULTY, PROFESSION, SUBJECT,
round(avg(cast(PROGRESS.NOTE as float(4))), 2) [AVG_NOTE]
from PROGRESS inner join STUDENT
on STUDENT.IDSTUDENT = STUDENT.IDSTUDENT
inner join GROUPS
on GROUPS.IDGROUP = STUDENT.IDGROUP
where GROUPS.FACULTY = 'ТОВ'
group by FACULTY, PROFESSION, SUBJECT

--5
select p1.SUBJECT as Дисциплина,
(select count(*) from PROGRESS p2
where p2.SUBJECT = p1.SUBJECT and p2.NOTE = p1.NOTE) as Количество
from PROGRESS p1
group by p1.NOTE, p1.SUBJECT,p1.IDSTUDENT
having NOTE between 8 and 9