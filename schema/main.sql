CREATE EXTENSION IF NOT EXISTS "uuid-ossp";

CREATE TABLE organizations (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    name VARCHAR(200) NOT NULL,
    type VARCHAR(50) NOT NULL CHECK (
        type IN ('company', 'branch', 'hospital', 'clinic', 'pharmacy')
    ),
    parent_id UUID REFERENCES organizations(id) ON DELETE CASCADE,
    registration_number VARCHAR(100),
    address TEXT,
    city VARCHAR(100),
    state VARCHAR(100),
    phone VARCHAR(20),
    email VARCHAR(150),
    is_active BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_org_parent ON organizations (parent_id);
CREATE INDEX idx_org_type ON organizations (type);

CREATE TABLE users (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    name VARCHAR(150),
    email VARCHAR(150) UNIQUE,
    phone VARCHAR(20),
    password TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_users_email ON users (email);

CREATE TABLE roles (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    name VARCHAR(100),
    description TEXT,
    is_system BOOLEAN DEFAULT FALSE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE permissions (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    name VARCHAR(150) UNIQUE,
    module VARCHAR(100),
    action VARCHAR(50),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE role_permissions (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    role_id UUID REFERENCES roles (id) ON DELETE CASCADE,
    permission_id UUID REFERENCES permissions (id) ON DELETE CASCADE
);

CREATE TABLE user_organizations (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    user_id UUID REFERENCES users (id) ON DELETE CASCADE,
    organization_id UUID REFERENCES organizations (id) ON DELETE CASCADE,
    role_id UUID REFERENCES roles (id),
    is_active BOOLEAN DEFAULT TRUE
);

CREATE INDEX idx_user_org_user ON user_organizations (user_id);

CREATE TABLE user_permissions (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    user_id UUID REFERENCES users (id) ON DELETE CASCADE,
    permission_id UUID REFERENCES permissions (id) ON DELETE CASCADE,
    is_allowed BOOLEAN
);

CREATE TABLE doctors (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    user_id UUID REFERENCES users (id) ON DELETE CASCADE,
    specialization VARCHAR(150),
    qualification TEXT,
    experience_years INT
);

CREATE TABLE patients (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    name VARCHAR(150),
    phone VARCHAR(20),
    gender VARCHAR(10),
    dob DATE,
    address TEXT,
    blood_group VARCHAR(5),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_patient_phone ON patients (phone);

CREATE TABLE appointments (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    facility_id UUID REFERENCES organizations (id),
    doctor_id UUID REFERENCES doctors (id),
    patient_id UUID REFERENCES patients (id),
    appointment_date DATE,
    appointment_time TIME,
    status VARCHAR(50),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_appt_date ON appointments (appointment_date);

CREATE TABLE prescriptions (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    appointment_id UUID REFERENCES appointments (id) ON DELETE CASCADE,
    facility_id UUID REFERENCES organizations (id),
    doctor_id UUID REFERENCES doctors(id),
    patient_id UUID REFERENCES patients(id),
    diagnosis TEXT,
    notes TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE prescription_items (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    prescription_id UUID REFERENCES prescriptions (id) ON DELETE CASCADE,
    medicine_name VARCHAR(200),
    dosage VARCHAR(100),
    frequency VARCHAR(100),
    duration VARCHAR(100),
    instructions TEXT
);

CREATE TABLE bills (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    facility_id UUID REFERENCES organizations (id),
    patient_id UUID REFERENCES patients(id),
    appointment_id UUID REFERENCES appointments(id),
    total_amount NUMERIC,
    discount NUMERIC DEFAULT 0,
    final_amount NUMERIC,
    payment_status VARCHAR(50),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_bill_patient ON bills (patient_id);

CREATE TABLE bill_items (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    bill_id UUID REFERENCES bills (id) ON DELETE CASCADE,
    item_name VARCHAR(200),
    quantity INT,
    price NUMERIC,
    total NUMERIC
);

CREATE TABLE medicines (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    name VARCHAR(200),
    manufacturer VARCHAR(200),
    composition TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE inventory (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    facility_id UUID REFERENCES organizations (id),
    medicine_id UUID REFERENCES medicines (id),
    stock INT,
    price NUMERIC,
    expiry_date DATE
);

CREATE INDEX idx_inventory_facility ON inventory (facility_id);

CREATE TABLE sales (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    facility_id UUID REFERENCES organizations (id),
    patient_id UUID REFERENCES patients(id),
    prescription_id UUID REFERENCES prescriptions(id),
    total_amount NUMERIC,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE sale_items (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    sale_id UUID REFERENCES sales (id) ON DELETE CASCADE,
    medicine_id UUID REFERENCES medicines (id),
    quantity INT,
    price NUMERIC,
    total NUMERIC
);

CREATE TABLE employees (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    company_id UUID REFERENCES organizations (id),
    name VARCHAR(150),
    phone VARCHAR(20),
    email VARCHAR(150),
    employee_code VARCHAR(100)
);

CREATE TABLE plans (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    company_id UUID REFERENCES organizations (id),
    name VARCHAR(150),
    coverage_amount NUMERIC,
    description TEXT
);

CREATE TABLE claims (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    patient_id UUID REFERENCES patients(id),
    company_id UUID REFERENCES organizations(id),
    bill_id UUID REFERENCES bills(id),
    claim_amount NUMERIC,
    status VARCHAR(50),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE notifications (
    id UUID PRIMARY KEY DEFAULT uuid_generate_v4 (),
    user_id UUID REFERENCES users (id),
    type VARCHAR(50),
    message TEXT,
    status VARCHAR(50),
    sent_at TIMESTAMP
);
