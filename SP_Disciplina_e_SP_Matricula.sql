use garutti;
go

CREATE PROCEDURE SP_CadastrarDisciplina
	@pSigla CHAR(2),
	@pNome VARCHAR(20),
	@pEmenta VARCHAR(20),
	@Carga_Horaria INT
AS
BEGIN
	INSERT INTO Disciplina(sigla, nome, ementa, carga_horaria) VALUES
	(@pSigla, @pNome, @pEmenta, @Carga_Horaria)
END;
GO

CREATE PROCEDURE SP_Matricula
	@pAno INT,
	@pSemestre INT,
	@pStatus CHAR(1),
	@pAluno INT
AS
BEGIN
	INSERT INTO Matricula(ano, semestre, [status], fk_aluno) VALUES
	(@pAno, @pSemestre, @pStatus, @pAluno)
END;