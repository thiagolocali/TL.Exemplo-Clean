db = db.getSiblingDB('CleanArchDb');

db.createCollection('products');

db.products.createIndex({ sku: 1 }, { unique: true, sparse: true });
db.products.createIndex({ category: 1 });
db.products.createIndex({ isActive: 1 });
db.products.createIndex({ createdAt: -1 });
db.products.createIndex(
  { name: "text", description: "text", sku: "text" },
  { name: "products_text_index" }
);

// Seed data
db.products.insertMany([
  {
    _id: "prod-001",
    name: "Notebook Pro 15",
    description: "Notebook de alta performance para desenvolvedores",
    price: 4999.99,
    stockQuantity: 50,
    category: "Eletrônicos",
    sku: "NTB-PRO-15",
    isActive: true,
    createdAt: new Date(),
    updatedAt: null
  },
  {
    _id: "prod-002",
    name: "Mouse Ergonômico",
    description: "Mouse sem fio ergonômico com bateria de longa duração",
    price: 299.90,
    stockQuantity: 200,
    category: "Periféricos",
    sku: "MSE-ERG-01",
    isActive: true,
    createdAt: new Date(),
    updatedAt: null
  }
]);

print('MongoDB inicializado com sucesso!');
