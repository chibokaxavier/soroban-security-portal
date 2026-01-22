-- Insert Company
INSERT INTO company (id, name, url, description, date, created_by) VALUES (1, 'Stellar Foundation', 'https://stellar.org', 'Stellar Development Foundation', NOW(), 1) ON CONFLICT (id) DO NOTHING;

-- Insert Protocol
INSERT INTO protocol (id, name, company_id, url, description, image, date, created_by) VALUES (1, 'Soroban Core', 1, 'https://soroban.stellar.org', 'Smart Contract Platform', NULL, NOW(), 1) ON CONFLICT (id) DO NOTHING;

-- Insert Auditor
INSERT INTO auditor (id, name, url, description, date, created_by) VALUES (1, 'CertiK', 'https://certik.com', 'Blockchain Security', NOW(), 1) ON CONFLICT (id) DO NOTHING;

-- Insert Report
INSERT INTO report (id, name, protocol_id, auditor_id, status, date, created_by, last_action_by, last_action_at, md_file)
VALUES (1, 'Soroban Core Audit 2025', 1, 1, 'approved', NOW(), 1, 1, NOW(), '# Sample Report Content')
ON CONFLICT (id) DO NOTHING;

-- Insert Vulnerabilities
INSERT INTO vulnerability (id, title, description, severity, status, report_id, report_url, category, date, created_by, last_action_by, last_action_at)
VALUES 
(1, 'Reentrancy in Token Contract', 'A reentrancy vulnerability was found in the token transfer function.', 'critical', 'approved', 1, '', 0, NOW(), 1, 1, NOW()),
(2, 'Unchecked Return Value', 'The return value of the low-level call is not checked.', 'high', 'approved', 1, '', 0, NOW(), 1, 1, NOW()),
(3, 'Missing Access Control', 'The owner function lacks access control modifiers.', 'medium', 'approved', 1, '', 0, NOW(), 1, 1, NOW()),
(4, 'Outdated Dependency', 'The contract uses an outdated version of the OpenZeppelin library.', 'low', 'approved', 1, '', 0, NOW(), 1, 1, NOW()),
(5, 'Gas Optimization', 'The loop can be optimized to save gas.', 'note', 'approved', 1, '', 0, NOW(), 1, 1, NOW())
ON CONFLICT (id) DO NOTHING;

-- Reset Sequences
SELECT setval('company_id_seq', (SELECT MAX(id) FROM company));
SELECT setval('protocol_id_seq', (SELECT MAX(id) FROM protocol));
SELECT setval('auditor_id_seq', (SELECT MAX(id) FROM auditor));
SELECT setval('report_id_seq', (SELECT MAX(id) FROM report));
SELECT setval('vulnerability_id_seq', (SELECT MAX(id) FROM vulnerability));
