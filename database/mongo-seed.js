// ─────────────────────────────────────────────────────────────────────────────
// mongo-seed.js — Seed completo para CleanArchDb
// Executar via: mongosh "mongodb://localhost:27017" --file mongo-seed.js
//          ou:  docker exec -i <container> mongosh --file /mongo-seed.js
// ─────────────────────────────────────────────────────────────────────────────

db = db.getSiblingDB('CleanArchDb');

// ═══════════════════════════════════════════════════════════════════════════════
// LIMPEZA (opcional — remova este bloco em produção)
// ═══════════════════════════════════════════════════════════════════════════════
db.products.drop();
db.clientes.drop();
db.empresas.drop();

// ═══════════════════════════════════════════════════════════════════════════════
// COLLECTION: products
// ═══════════════════════════════════════════════════════════════════════════════
db.createCollection('products');

db.products.createIndex({ sku: 1 },        { unique: true });
db.products.createIndex({ category: 1 });
db.products.createIndex({ isActive: 1 });
db.products.createIndex({ createdAt: -1 });
db.products.createIndex(
  { name: "text", description: "text", sku: "text" },
  { name: "products_text_search" }
);

db.products.insertMany([
  {
    _id: "prod-001",
    name: "Notebook Pro 15",
    description: "Notebook de alta performance para desenvolvedores, Intel Core i7, 32GB RAM, SSD 1TB",
    price: NumberDecimal("4999.99"),
    stockQuantity: 50,
    category: "Eletrônicos",
    sku: "NTB-PRO-15",
    isActive: true,
    createdAt: new Date("2025-01-10T10:00:00Z"),
    updatedAt: null
  },
  {
    _id: "prod-002",
    name: "Mouse Ergonômico Sem Fio",
    description: "Mouse sem fio ergonômico com bateria de longa duração, DPI ajustável e receptor USB nano",
    price: NumberDecimal("299.90"),
    stockQuantity: 200,
    category: "Periféricos",
    sku: "MSE-ERG-01",
    isActive: true,
    createdAt: new Date("2025-01-11T09:00:00Z"),
    updatedAt: null
  },
  {
    _id: "prod-003",
    name: "Teclado Mecânico RGB",
    description: "Teclado mecânico com switches blue, iluminação RGB programável e layout ABNT2",
    price: NumberDecimal("549.00"),
    stockQuantity: 120,
    category: "Periféricos",
    sku: "TEC-MEC-RGB",
    isActive: true,
    createdAt: new Date("2025-01-12T11:30:00Z"),
    updatedAt: null
  },
  {
    _id: "prod-004",
    name: "Monitor 27\" 4K IPS",
    description: "Monitor 27 polegadas resolução 4K UHD, painel IPS, 144Hz, compatível com HDR400",
    price: NumberDecimal("2199.00"),
    stockQuantity: 35,
    category: "Monitores",
    sku: "MON-27-4K",
    isActive: true,
    createdAt: new Date("2025-01-13T14:00:00Z"),
    updatedAt: null
  },
  {
    _id: "prod-005",
    name: "Headset Gamer 7.1",
    description: "Headset com som surround virtual 7.1, microfone retrátil com cancelamento de ruído",
    price: NumberDecimal("399.90"),
    stockQuantity: 80,
    category: "Áudio",
    sku: "HDS-GMR-71",
    isActive: true,
    createdAt: new Date("2025-01-14T08:00:00Z"),
    updatedAt: null
  },
  {
    _id: "prod-006",
    name: "SSD NVMe 1TB",
    description: "SSD M.2 NVMe PCIe 4.0, leitura até 7000 MB/s, escrita até 6500 MB/s",
    price: NumberDecimal("699.00"),
    stockQuantity: 150,
    category: "Armazenamento",
    sku: "SSD-NVME-1T",
    isActive: true,
    createdAt: new Date("2025-01-15T10:00:00Z"),
    updatedAt: null
  },
  {
    _id: "prod-007",
    name: "Cadeira Gamer Executive",
    description: "Cadeira gamer ergonômica com apoio lombar ajustável, braços 4D e reclinação até 180°",
    price: NumberDecimal("1299.00"),
    stockQuantity: 25,
    category: "Mobiliário",
    sku: "CAD-GMR-EXC",
    isActive: true,
    createdAt: new Date("2025-01-16T09:30:00Z"),
    updatedAt: null
  },
  {
    _id: "prod-008",
    name: "Webcam Full HD 1080p",
    description: "Webcam com resolução Full HD, autofoco, microfone estéreo integrado e compatível com USB-C",
    price: NumberDecimal("249.90"),
    stockQuantity: 90,
    category: "Periféricos",
    sku: "CAM-FHD-01",
    isActive: false,
    createdAt: new Date("2025-01-17T11:00:00Z"),
    updatedAt: new Date("2025-02-01T15:00:00Z")
  }
]);

print('✔ products: ' + db.products.countDocuments() + ' documentos inseridos');

// ═══════════════════════════════════════════════════════════════════════════════
// COLLECTION: empresas
// ═══════════════════════════════════════════════════════════════════════════════
db.createCollection('empresas');

db.empresas.createIndex({ idEmpresa: 1 }, { unique: true });
db.empresas.createIndex({ isActive: 1 });
db.empresas.createIndex({ createdAt: -1 });
db.empresas.createIndex(
  { razaoSocial: "text" },
  { name: "empresas_text_search" }
);

db.empresas.insertMany([
  {
    _id: "emp-001",
    idEmpresa: 1001,
    razaoSocial: "Tech Solutions Ltda",
    cnpj: "12.345.678/0001-90",
    email: "contato@techsolutions.com.br",
    isActive: true,
    createdAt: new Date("2025-01-05T08:00:00Z"),
    updatedAt: null
  },
  {
    _id: "emp-002",
    idEmpresa: 1002,
    razaoSocial: "Inovação Digital S.A.",
    cnpj: "98.765.432/0001-10",
    email: "financeiro@inovacaodigital.com.br",
    isActive: true,
    createdAt: new Date("2025-01-06T09:00:00Z"),
    updatedAt: null
  },
  {
    _id: "emp-003",
    idEmpresa: 1003,
    razaoSocial: "Comércio Online Express ME",
    cnpj: "11.222.333/0001-44",
    email: "vendas@onlineexpress.com.br",
    isActive: true,
    createdAt: new Date("2025-01-07T10:00:00Z"),
    updatedAt: null
  },
  {
    _id: "emp-004",
    idEmpresa: 1004,
    razaoSocial: "Distribuidora Nacional Eireli",
    cnpj: "55.666.777/0001-88",
    email: "logistica@distribuidoranacional.com.br",
    isActive: true,
    createdAt: new Date("2025-01-08T11:00:00Z"),
    updatedAt: null
  },
  {
    _id: "emp-005",
    idEmpresa: 1005,
    razaoSocial: "StartUp Veloz Ltda",
    cnpj: "22.333.444/0001-55",
    email: null,
    isActive: false,
    createdAt: new Date("2025-01-09T12:00:00Z"),
    updatedAt: new Date("2025-03-01T10:00:00Z")
  }
]);

print('✔ empresas: ' + db.empresas.countDocuments() + ' documentos inseridos');

// ═══════════════════════════════════════════════════════════════════════════════
// COLLECTION: clientes
// ═══════════════════════════════════════════════════════════════════════════════
db.createCollection('clientes');

db.clientes.createIndex({ email: 1 },      { unique: true, sparse: true });
db.clientes.createIndex({ clienteId: 1 },  { unique: true });
db.clientes.createIndex({ isActive: 1 });
db.clientes.createIndex({ createdAt: -1 });
db.clientes.createIndex(
  { nome: "text", email: "text" },
  { name: "clientes_text_search" }
);

db.clientes.insertMany([
  {
    _id: "cli-001",
    clienteId: 101,
    nome: "Ana Paula Ferreira",
    email: "ana.ferreira@email.com",
    isActive: true,
    endereco: {
      rua: "Rua das Flores, 123",
      cidade: "São Paulo"
    },
    nacionalidade: {
      pais: "Brasil"
    },
    dataNascimento: new Date("1990-04-15"),
    createdAt: new Date("2025-01-20T09:00:00Z"),
    updatedAt: null
  },
  {
    _id: "cli-002",
    clienteId: 102,
    nome: "Carlos Eduardo Santos",
    email: "carlos.santos@email.com",
    isActive: true,
    endereco: {
      rua: "Av. Paulista, 1500",
      cidade: "São Paulo"
    },
    nacionalidade: {
      pais: "Brasil"
    },
    dataNascimento: new Date("1985-08-22"),
    createdAt: new Date("2025-01-21T10:00:00Z"),
    updatedAt: null
  },
  {
    _id: "cli-003",
    clienteId: 103,
    nome: "Mariana Costa Oliveira",
    email: "mariana.oliveira@email.com",
    isActive: true,
    endereco: {
      rua: "Rua XV de Novembro, 400",
      cidade: "Curitiba"
    },
    nacionalidade: {
      pais: "Brasil"
    },
    dataNascimento: new Date("1993-11-30"),
    createdAt: new Date("2025-01-22T11:00:00Z"),
    updatedAt: null
  },
  {
    _id: "cli-004",
    clienteId: 104,
    nome: "João Pedro Lima",
    email: "joao.lima@email.com",
    isActive: true,
    endereco: {
      rua: "Rua do Comércio, 88",
      cidade: "Belo Horizonte"
    },
    nacionalidade: {
      pais: "Brasil"
    },
    dataNascimento: new Date("1978-03-05"),
    createdAt: new Date("2025-01-23T12:00:00Z"),
    updatedAt: null
  },
  {
    _id: "cli-005",
    clienteId: 105,
    nome: "Fernanda Gomes Rocha",
    email: "fernanda.rocha@email.com",
    isActive: true,
    endereco: {
      rua: "Av. Beira Mar, 2200",
      cidade: "Florianópolis"
    },
    nacionalidade: {
      pais: "Brasil"
    },
    dataNascimento: new Date("1995-06-18"),
    createdAt: new Date("2025-01-24T13:00:00Z"),
    updatedAt: null
  },
  {
    _id: "cli-006",
    clienteId: 106,
    nome: "Lucas Mendes Barbosa",
    email: "lucas.barbosa@email.com",
    isActive: true,
    endereco: {
      rua: "Rua da Consolação, 900",
      cidade: "São Paulo"
    },
    nacionalidade: {
      pais: "Brasil"
    },
    dataNascimento: new Date("2000-12-01"),
    createdAt: new Date("2025-01-25T14:00:00Z"),
    updatedAt: null
  },
  {
    _id: "cli-007",
    clienteId: 107,
    nome: "Sophie Müller",
    email: "sophie.muller@email.com",
    isActive: true,
    endereco: {
      rua: "Rua XIV, 55",
      cidade: "Porto Alegre"
    },
    nacionalidade: {
      pais: "Alemanha"
    },
    dataNascimento: new Date("1988-07-14"),
    createdAt: new Date("2025-01-26T15:00:00Z"),
    updatedAt: null
  },
  {
    _id: "cli-008",
    clienteId: 108,
    nome: "Roberto Alves Pinto",
    email: "roberto.pinto@email.com",
    isActive: false,
    endereco: {
      rua: "Av. Brasil, 5000",
      cidade: "Rio de Janeiro"
    },
    nacionalidade: {
      pais: "Brasil"
    },
    dataNascimento: new Date("1975-09-09"),
    createdAt: new Date("2025-01-27T09:00:00Z"),
    updatedAt: new Date("2025-03-10T12:00:00Z")
  }
]);

print('✔ clientes: ' + db.clientes.countDocuments() + ' documentos inseridos');

// ═══════════════════════════════════════════════════════════════════════════════
// RESUMO FINAL
// ═══════════════════════════════════════════════════════════════════════════════
print('');
print('═══════════════════════════════════════════════');
print('  Seed concluído — CleanArchDb');
print('  products : ' + db.products.countDocuments());
print('  empresas : ' + db.empresas.countDocuments());
print('  clientes : ' + db.clientes.countDocuments());
print('═══════════════════════════════════════════════');
