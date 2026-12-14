use garutti
go

CREATE PROCEDURE SP_Cadastrar_Aluno
	@pRA int,
	@pNome varchar(50),
	@pCPF varchar(11),
	@pTelefone INT = NULL,
	@pTipoTelefone Varchar(10) = NULL
AS
BEGIN
	INSERT INTO Aluno(ra, nome, cpf) VALUES
	(@pRA, @pNome, @pCpf);

	IF(@pTelefone Is not null and @pTipoTelefone is not null)
	begin
		Insert into Telefone(numero, tipo, FK_ALUNO) Values
		(@pTelefone, @pTipoTelefone, @pRA)
	end
END;

EXEC SP_CADASTRAR_ALUNO
	12345, 'Jhonatan', '11122233345', 1234556, 'Celular'

EXEC SP_CADASTRAR_ALUNO
	23412, 'Anderson', '22211133345', 123456122, 'Residencial'

EXEC SP_CADASTRAR_ALUNO
	983621, 'Jefersson', '45467898200'

SELECT a.ra, a.nome, a.cpf, t.numero FROM Aluno a
LEFT JOIN telefone t on a.ra=t.FK_ALUNO