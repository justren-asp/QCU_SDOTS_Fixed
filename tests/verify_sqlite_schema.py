from pathlib import Path
import sqlite3, re, tempfile
root = Path(__file__).resolve().parents[1] / "QCU_SDOTS" / "db"
source = (root / "qcu_sdots_db.sql").read_text(encoding="utf-8-sig")
with tempfile.TemporaryDirectory() as folder:
    db = sqlite3.connect(Path(folder) / "test.db")
    db.execute("PRAGMA foreign_keys=ON")
    db.executescript((root / "001_foundation.sql").read_text())
    tables = set(re.findall(r"CREATE TABLE `(\w+)`", source))
    assert tables == {r[0] for r in db.execute("SELECT name FROM sqlite_master WHERE type='table' AND name NOT LIKE 'sqlite_%'")}
    for name in sorted(tables):
        rows = db.execute(f"SELECT * FROM {name} ORDER BY 1").fetchall()
        block = re.search(rf"INSERT INTO `{name}` [^\n]+ VALUES\n(.*?);\s*\n\s*\n", source, re.S)
        expected = db.execute("SELECT * FROM (VALUES "+block[1]+") ORDER BY 1").fetchall() if block and name != "users" else []
        assert rows == expected, name
        print(name, len(rows))
    for table, ddl in re.findall(r"ALTER TABLE `(\w+)`\s+(ADD PRIMARY KEY.*?);",source,re.S):
        primary = re.search(r"PRIMARY KEY \(`(\w+)`\)",ddl)[1]
        assert [r[1] for r in db.execute(f"PRAGMA table_info({table})") if r[5]] == [primary]
        indexes = {r[1]:r[2] for r in db.execute(f"PRAGMA index_list({table})")}
        for unique, index, col in re.findall(r"ADD (UNIQUE )?KEY `(\w+)` \(`(\w+)`\)",ddl):
            assert indexes[index] == bool(unique)
            assert [r[2] for r in db.execute(f"PRAGMA index_info({index})")] == [col]
    for table, ddl in re.findall(r"ALTER TABLE `(\w+)`\s+(ADD CONSTRAINT.*?);",source,re.S):
        constraints=re.findall(r"FOREIGN KEY \(`(\w+)`\) REFERENCES `(\w+)` \(`(\w+)`\)(?: ON DELETE (CASCADE|SET NULL))? ON UPDATE CASCADE",ddl)
        expected={(child,parent,key,"CASCADE",delete or "NO ACTION") for child,parent,key,delete in constraints}
        assert expected == {(r[3],r[2],r[4],r[5],r[6]) for r in db.execute(f"PRAGMA foreign_key_list({table})")}
    assert db.execute("PRAGMA integrity_check").fetchall()==[("ok",)]
    assert not db.execute("PRAGMA foreign_key_check").fetchall()
    assert db.execute("PRAGMA user_version").fetchone() == (1,)
    assert db.execute("PRAGMA application_id").fetchone() == (0x51435553,)
    db.execute("UPDATE departments SET is_active=0 WHERE department_id=1")
    db.commit()
    db.close()
    with sqlite3.connect(Path(folder) / "test.db") as reopened:
        assert reopened.execute("SELECT is_active FROM departments WHERE department_id=1").fetchone() == (0,)
        assert reopened.execute("PRAGMA user_version").fetchone() == (1,)
    reopened.close()
print("Schema, seeds, indexes, FK actions and integrity passed.")
