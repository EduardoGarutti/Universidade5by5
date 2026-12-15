use garutti;
go

CREATE OR ALTER TRIGGER TR_MatriculaStatus
On Matricula
After Insert
as begin
	update matricula
	set [status] = 'A'
	where  matricula.id = (Select id from inserted)
end

CREATE OR ALTER PROCEDURE SP_MATRICULA
	@pAno int,
	@pSemestre int,
	@pAluno int
AS
BEGIN
	Insert into matricula (Ano, semestre, fk_Aluno) Values
	(@pAno, @pSemestre, @pAluno)
END

select * from aluno

EXEC SP_MATRICULA 2026, 1 , 12345


select * from matricula

CREATE TABLE [Log](
	ID INT NOT NULL Identity,
	DataHora Datetime not null default getdate(),
	tabela varchar(20) not null,
	acao varchar(max) not null,
	[IP] varchar(15) not null
);
go

CREATE OR ALTER TRIGGER TR_GerarLog
ON Aluno
AFTER INSERT
AS Begin
	INSERT INTO [Log] (tabela, acao) VALUES 
	('Aluno', 'Inserido um novo aluno')
END