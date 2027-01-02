codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable1: Record Catalog;
        MyTable2: Record "Global Setup";
        MyTable3: Record "Single Sign-On";
        MyTable4: Record "Reentry Permit";
        MyTable5: Record Backlog;
        MyTable6: Record Logo;
        MyTable7: Record MyCatalogLine;
    begin
        if [|MyTable1.Count() = 1|] then;
        if [|MyTable2.Count() = 1|] then;
        if [|MyTable3.Count() = 1|] then;
        if [|MyTable4.Count() = 1|] then;
        if [|MyTable5.Count() = 1|] then;
        if [|MyTable6.Count() = 1|] then;
        if [|MyTable7.Count() = 1|] then;
    end;
}

table 50100 Catalog
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50101 "Global Setup"
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50102 "Single Sign-On"
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50103 "Reentry Permit"
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50104 Backlog
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50105 Logo
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}

table 50106 MyCatalogLine
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
