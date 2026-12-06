--1
use UNIVER;
DROP VIEW [Преподаватель]
CREATE VIEW [Преподаватель]
AS SELECT TEACHER.TEACHER [Код],
           TEACHER.TEACHER_NAME [Имя преподователя],
           TEACHER.GENDER  [Пол],
		   TEACHER.PULPIT [Код кафедры]
FROM TEACHER;

select * from Преподаватель

--2
CREATE VIEW [Количество кафедр]
AS SELECT FACULTY.FACULTY_NAME [Факультет],
           count(*)[Количество кафедр]
FROM FACULTY inner join PULPIT
on FACULTY.FACULTY = PULPIT.FACULTY
group by FACULTY.FACULTY_NAME

select * from [Количество кафедр]




--3
DROP VIEW [Аудитории]
CREATE VIEW [Аудитории]
AS SELECT AUDITORIUM.AUDITORIUM [Код],
            AUDITORIUM.AUDITORIUM_TYPE [Наименование]
FROM AUDITORIUM
where AUDITORIUM_TYPE like 'ЛК%'

insert Аудитории values(326,'ЛК-К')
DROP VIEW[Аудитории]
select * from Аудитории



--4
DROP VIEW [Лекционные_аудитории]
CREATE VIEW [Лекционные_аудитории]
AS SELECT AUDITORIUM.AUDITORIUM [Код],
           AUDITORIUM.AUDITORIUM_TYPE [Наименование]
FROM AUDITORIUM
where AUDITORIUM_TYPE like 'ЛК%' with check option

insert Лекционные_аудитории values(124,'ЛБ-К')
DROP VIEW[Лекционные_аудитории]
select * from [Лекционные_аудитории]



--5
CREATE VIEW [Дисциплины]
AS SELECT top 100 SUBJECT.SUBJECT [Код],
            SUBJECT.SUBJECT_NAME [Наименование],
			SUBJECT.PULPIT [Код кафедры]
FROM SUBJECT
order by Наименование

DROP VIEW[Дисциплины]
select * from Дисциплины




--6
ALTER VIEW [Количество кафедр] with schemabinding
AS SELECT FACULTY.FACULTY_NAME [Факультет],
           count(*)[Количество кафедр]
FROM dbo.FACULTY inner join dbo.PULPIT
on FACULTY.FACULTY = PULPIT.FACULTY
group by FACULTY.FACULTY_NAME

select * from dbo.[Количество кафедр];
ALTER TABLE dbo.FACULTY
DROP COLUMN FACULTY_NAME;