INSERT INTO Categories (category_name) VALUES (N'Bouquets'), (N'Potted Plants');

INSERT INTO Products (product_name, category_id, price, description, image_name)
SELECT N'Red Rose Bouquet', id, 49.90, N'A bouquet of fresh red roses', N'red-rose-bouquet.jpg'
FROM Categories WHERE category_name = N'Bouquets';

INSERT INTO Products (product_name, category_id, price, description, image_name)
SELECT N'Mini Orchid', id, 129.00, N'A potted flowering orchid', N'mini-orchid.jpg'
FROM Categories WHERE category_name = N'Potted Plants';