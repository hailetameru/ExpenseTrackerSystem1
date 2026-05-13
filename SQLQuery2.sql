CREATE TABLE Transactionn (
    Transaction_id INT PRIMARY KEY IDENTITY(1,1),
    User_id INT,
    category_id INT,
    amount DECIMAL(10,2) NOT NULL,
    balance DECIMAL(10,2) DEFAULT 0,
    date DATE NOT NULL,

    CONSTRAINT FK_Transaction_Users
        FOREIGN KEY (User_id)
        REFERENCES Users(User_id)
        ON DELETE CASCADE,

    CONSTRAINT FK_Transaction_Categories
        FOREIGN KEY (category_id)
        REFERENCES Categorie(category_id)
        ON DELETE CASCADE
);