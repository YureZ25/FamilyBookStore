merge Genres as target
using (values
(N'Классическая проза'),
(N'Современная проза'),
(N'Поэзия'),
(N'Фольклор'),
(N'Фантастика'),
(N'Фэнтези'),
(N'Манга'),
(N'Комикс'),
(N'Ранобэ'),
(N'Детектив'),
(N'Приключения'),
(N'Философия'),
(N'IT')) as source(Name)
on target.Name = source.Name
when not matched 
then insert (Name) values (source.Name);
