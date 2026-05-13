CREATE TABLE Trans (
    Transaction_id INT PRIMARY KEY IDENTITY(1,1),
    User_id INT,
    category_id INT,
    amount DECIMAL(10,2),
    date DATE,
    balance DECIMAL(10,2) DEFAULT 0,

    CONSTRAINT FK_Trans_Users
        FOREIGN KEY (User_id)
        REFERENCES Users(User_id)
        ON DELETE CASCADE,

    CONSTRAINT FK_Trans_Categories
        FOREIGN KEY (category_id)
        REFERENCES Categorie(category_id)
        ON DELETE CASCADE
);
SELECT * FROM sys.tables WHERE name = 'Trans';