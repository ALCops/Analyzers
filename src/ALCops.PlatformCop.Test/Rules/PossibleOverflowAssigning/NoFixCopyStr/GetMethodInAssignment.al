codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyTable: Record MyTable;
        MyOther: Record MyOther;
        DocumentNo: Code[20];
        MyCode: Code[10];
        Found: Boolean;
    begin
        Found := MyOther.Get([|StrSubstNo('%1%2', MyCode, MyCode)|]);
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; "Document No."; Code[20]) { }
        field(2; "No."; Code[10]) { }
    }
    keys
    {
        key(PK; "Document No.", "No.") { }
    }
}

table 50101 MyOther
{
    fields
    {
        field(1; "No."; Code[10]) { }
    }
}
