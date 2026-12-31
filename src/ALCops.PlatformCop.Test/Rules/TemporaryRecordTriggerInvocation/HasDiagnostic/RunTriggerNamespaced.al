namespace MyPublisher.MyExtension.MyAppDomain;

codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        TempMyTable: Record MyPublisher.MyExtension.MyAppDomain.MyTable temporary;
    begin
        [|TempMyTable.Validate(MyField, 1)|];
        [|TempMyTable.Insert(true)|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
    }
}
