CREATE TABLE Receitas(
idReceita INT PRIMARY KEY IDENTITY(1,1),
nomeReceita VARCHAR(255) NOT NULL,
ingredientes VARCHAR(MAX) NOT NULL,
modoPreparo VARCHAR(MAX),
categoria BIT NOT NULL
)

CREATE TABLE Ingredientes (
idIngrediente INT PRIMARY KEY IDENTITY(1,1),
descricaoIngrediente VARCHAR(255),
idReceita INT NOT NULL,
FOREIGN KEY (idReceita) REFERENCES Receitas(idReceita)
);