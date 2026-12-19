UPDATE dbo.Products
SET Category = N'Soups'
WHERE ProductName = N'Lentil Soup';

IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductName = N'Tomato Soup')
    INSERT INTO dbo.Products (ProductName, Price, ImagePath, Category, Description, Ingredients, WeightGrams, StockQuantity, IsAvailable)
    VALUES (N'Tomato Soup', 80.00, NULL, N'Soups', N'Silky tomato soup cooked with ripe tomatoes, butter, and mild spices, topped with grated kashar cheese and croutons.', N'Ripe tomatoes, butter, flour, tomato paste, milk, vegetable broth, seasonings, kashar cheese, croutons', 250, 35, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductName = N'Ezogelin Soup')
    INSERT INTO dbo.Products (ProductName, Price, ImagePath, Category, Description, Ingredients, WeightGrams, StockQuantity, IsAvailable)
    VALUES (N'Ezogelin Soup', 80.00, NULL, N'Soups', N'Hearty traditional Turkish soup made with red lentils, bulgur, rice, and aromatic mint and pepper spices.', N'Red lentils, bulgur, rice, onion, tomato paste, pepper paste, butter, dried mint, paprika', 250, 35, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductName = N'Chicken Noodle Soup')
    INSERT INTO dbo.Products (ProductName, Price, ImagePath, Category, Description, Ingredients, WeightGrams, StockQuantity, IsAvailable)
    VALUES (N'Chicken Noodle Soup', 90.00, NULL, N'Soups', N'Comforting slow-simmered chicken broth with shredded chicken breast, tender egg noodles, and a touch of lemon.', N'Chicken breast, chicken broth, egg noodles, carrot, butter, flour, black pepper, parsley', 270, 30, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductName = N'Hummus')
    INSERT INTO dbo.Products (ProductName, Price, ImagePath, Category, Description, Ingredients, WeightGrams, StockQuantity, IsAvailable)
    VALUES (N'Hummus', 85.00, NULL, N'Starters', N'Creamy blended chickpeas with tahini, lemon juice, and garlic, finished with warm spiced olive oil.', N'Chickpeas, tahini, olive oil, lemon juice, garlic, cumin, salt, paprika', 180, 25, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductName = N'Shepherd Salad')
    INSERT INTO dbo.Products (ProductName, Price, ImagePath, Category, Description, Ingredients, WeightGrams, StockQuantity, IsAvailable)
    VALUES (N'Shepherd Salad', 75.00, NULL, N'Starters', N'Finely diced fresh tomatoes, cucumbers, green peppers, and onions dressed with olive oil and lemon.', N'Tomato, cucumber, green pepper, red onion, parsley, olive oil, lemon juice, salt', 250, 35, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductName = N'Iskender Kebab')
    INSERT INTO dbo.Products (ProductName, Price, ImagePath, Category, Description, Ingredients, WeightGrams, StockQuantity, IsAvailable)
    VALUES (N'Iskender Kebab', 310.00, NULL, N'Main Courses', N'Thinly sliced beef doner over toasted pita bread with rich tomato sauce, melted butter, and fresh yogurt.', N'Beef doner, pide bread, tomato sauce, butter, yogurt, roasted pepper, tomato', 360, 20, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductName = N'Grilled Meatballs')
    INSERT INTO dbo.Products (ProductName, Price, ImagePath, Category, Description, Ingredients, WeightGrams, StockQuantity, IsAvailable)
    VALUES (N'Grilled Meatballs', 240.00, NULL, N'Main Courses', N'Juicy house-seasoned beef meatballs grilled to perfection, served with rice, grilled peppers, and tomatoes.', N'Minced beef, onion, breadcrumbs, garlic, cumin, black pepper, parsley, rice', 300, 25, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductName = N'Lahmacun')
    INSERT INTO dbo.Products (ProductName, Price, ImagePath, Category, Description, Ingredients, WeightGrams, StockQuantity, IsAvailable)
    VALUES (N'Lahmacun', 110.00, NULL, N'Main Courses', N'Thin crispy stone-baked flatbread topped with spiced minced meat, herbs, and tomatoes, served with lemon and parsley.', N'Wheat flour, minced beef, tomato, pepper, onion, parsley, paprika, lemon', 190, 40, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductName = N'Pistachio Baklava')
    INSERT INTO dbo.Products (ProductName, Price, ImagePath, Category, Description, Ingredients, WeightGrams, StockQuantity, IsAvailable)
    VALUES (N'Pistachio Baklava', 165.00, NULL, N'Desserts', N'Flaky handmade phyllo layers filled with finely crushed Antep pistachios and sweetened with light syrup.', N'Phyllo dough, Antep pistachio, clarified butter, sugar, water, lemon juice', 150, 25, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductName = N'Baked Rice Pudding')
    INSERT INTO dbo.Products (ProductName, Price, ImagePath, Category, Description, Ingredients, WeightGrams, StockQuantity, IsAvailable)
    VALUES (N'Baked Rice Pudding', 115.00, NULL, N'Desserts', N'Creamy oven-baked Turkish rice pudding with a caramelized top, lightly garnished with crushed hazelnuts.', N'Whole milk, rice, sugar, starch, egg yolk, vanilla, hazelnuts', 220, 20, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductName = N'Salgam Juice')
    INSERT INTO dbo.Products (ProductName, Price, ImagePath, Category, Description, Ingredients, WeightGrams, StockQuantity, IsAvailable)
    VALUES (N'Salgam Juice', 35.00, NULL, N'Drinks', N'Chilled traditional fermented purple carrot and turnip drink, a classic pairing for Adana kebabs.', N'Purple carrot, turnip, bulgur flour, water, rock salt', 300, 45, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductName = N'Homemade Lemonade')
    INSERT INTO dbo.Products (ProductName, Price, ImagePath, Category, Description, Ingredients, WeightGrams, StockQuantity, IsAvailable)
    VALUES (N'Homemade Lemonade', 55.00, NULL, N'Drinks', N'Refreshing house-made lemonade infused with grated lemon zest and fresh mint leaves.', N'Fresh lemons, lemon zest, sugar, filtered water, fresh mint', 330, 40, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductName = N'Turkish Tea')
    INSERT INTO dbo.Products (ProductName, Price, ImagePath, Category, Description, Ingredients, WeightGrams, StockQuantity, IsAvailable)
    VALUES (N'Turkish Tea', 25.00, NULL, N'Drinks', N'Freshly brewed aromatic Rize black tea served hot in a traditional tulip-shaped glass.', N'Black tea leaves, filtered water', 120, 100, 1);

IF NOT EXISTS (SELECT 1 FROM dbo.Products WHERE ProductName = N'Chicken Skewers')
    INSERT INTO dbo.Products (ProductName, Price, ImagePath, Category, Description, Ingredients, WeightGrams, StockQuantity, IsAvailable)
    VALUES (N'Chicken Skewers', 230.00, NULL, N'Main Courses', N'Tender marinated chicken thigh cubes grilled on skewers, served with bulgur pilaf, grilled peppers, and tomatoes.', N'Chicken thigh, yogurt, tomato paste, pepper paste, olive oil, garlic, paprika, bulgur, pepper, tomato', 300, 25, 1);

-- Resim yollarini ayarla (dosyalar: RestaurantWeb/Content/ProductImages)
UPDATE dbo.Products SET ImagePath = N'~/Content/ProductImages/adana-kebab.jpg'         WHERE ProductName = N'Adana Kebab';
UPDATE dbo.Products SET ImagePath = N'~/Content/ProductImages/lentil-soup.jpg'         WHERE ProductName = N'Lentil Soup';
UPDATE dbo.Products SET ImagePath = N'~/Content/ProductImages/kunefe.jpg'              WHERE ProductName = N'Kunefe';
UPDATE dbo.Products SET ImagePath = N'~/Content/ProductImages/ayran.jpg'               WHERE ProductName = N'Ayran';
UPDATE dbo.Products SET ImagePath = N'~/Content/ProductImages/tomato-soup.jpg'         WHERE ProductName = N'Tomato Soup';
UPDATE dbo.Products SET ImagePath = N'~/Content/ProductImages/ezogelin-soup.jpg'       WHERE ProductName = N'Ezogelin Soup';
UPDATE dbo.Products SET ImagePath = N'~/Content/ProductImages/chicken-noodle-soup.jpg' WHERE ProductName = N'Chicken Noodle Soup';
UPDATE dbo.Products SET ImagePath = N'~/Content/ProductImages/hummus.jpg'              WHERE ProductName = N'Hummus';
UPDATE dbo.Products SET ImagePath = N'~/Content/ProductImages/shepherd-salad.jpg'      WHERE ProductName = N'Shepherd Salad';
UPDATE dbo.Products SET ImagePath = N'~/Content/ProductImages/iskender-kebab.jpg'      WHERE ProductName = N'Iskender Kebab';
UPDATE dbo.Products SET ImagePath = N'~/Content/ProductImages/grilled-meatballs.jpg'   WHERE ProductName = N'Grilled Meatballs';
UPDATE dbo.Products SET ImagePath = N'~/Content/ProductImages/lahmacun.jpg'            WHERE ProductName = N'Lahmacun';
UPDATE dbo.Products SET ImagePath = N'~/Content/ProductImages/pistachio-baklava.jpg'   WHERE ProductName = N'Pistachio Baklava';
UPDATE dbo.Products SET ImagePath = N'~/Content/ProductImages/baked-rice-pudding.jpg'  WHERE ProductName = N'Baked Rice Pudding';
UPDATE dbo.Products SET ImagePath = N'~/Content/ProductImages/turnip-juice.jpg'        WHERE ProductName = N'Salgam Juice';
UPDATE dbo.Products SET ImagePath = N'~/Content/ProductImages/homemade-lemonade.jpg'   WHERE ProductName = N'Homemade Lemonade';
UPDATE dbo.Products SET ImagePath = N'~/Content/ProductImages/turkish-tea.jpg'         WHERE ProductName = N'Turkish Tea';
UPDATE dbo.Products SET ImagePath = N'~/Content/ProductImages/chicken-skewers.jpg'     WHERE ProductName = N'Chicken Skewers';

SELECT COUNT(*) AS ToplamUrun FROM dbo.Products;