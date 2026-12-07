INSERT INTO Categories (category_name) VALUES (N'Shirts'), (N'Pants');

INSERT INTO Products (product_name, category_id, price, description, image_name)
SELECT N'T-Shirt', id, 49.90, N'Cotton shirt', N'shirt.jpg'
FROM Categories WHERE category_name = N'Shirts';

INSERT INTO Products (product_name, category_id, price, description, image_name)
SELECT N'Jeans', id, 129.00, N'Blue jeans', N'jeans.jpg'
FROM Categories WHERE category_name = N'Pants';