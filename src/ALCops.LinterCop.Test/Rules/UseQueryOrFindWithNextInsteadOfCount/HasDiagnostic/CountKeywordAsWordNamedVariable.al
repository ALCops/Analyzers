codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable1: Record "Change Log";
        MyTable2: Record "import log";
        MyTable3: Record "G/L Account";
        MyTable4: Record "GL Account";
        MyTable5: Record "Posted Document";
        MyTable6: Record "Document (Archive)";
        MyTable7: Record "Log2";
        MyTable8: Record MyLogLine;
        MyTable9: Record GLAccount;
        MyTable10: Record VATEntry;
        MyTable11: Record CUSTLEDGER_LOG;
    begin
        if [|MyTable1.Count() = 1|] then;
        if [|MyTable2.Count() = 1|] then;
        if [|MyTable3.Count() = 1|] then;
        if [|MyTable4.Count() = 1|] then;
        if [|MyTable5.Count() = 1|] then;
        if [|MyTable6.Count() = 1|] then;
        if [|MyTable7.Count() = 1|] then;
        if [|MyTable8.Count() = 1|] then;
        if [|MyTable9.Count() = 1|] then;
        if [|MyTable10.Count() = 1|] then;
        if [|MyTable11.Count() = 1|] then;
    end;
}

table 50100 "Change Log"
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50101 "import log"
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50102 "G/L Account"
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50103 "GL Account"
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50104 "Posted Document"
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50105 "Document (Archive)"
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50106 "Log2"
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50107 MyLogLine
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50108 GLAccount
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50109 VATEntry
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50110 CUSTLEDGER_LOG
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
