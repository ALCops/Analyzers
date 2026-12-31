namespace MyPublisher.MyExtension.MyAppDomain;

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Integer) { }
        field(2; Result; Integer) { }
    }
}

codeunit 50100 MyCodeunit
{
    procedure Compute() Result: Integer
    var
        MyRecord: Record MyPublisher.MyExtension.MyAppDomain.MyTable;
    begin
        MyRecord.Result := 5;
        [|exit(1);|]
    end;
}
