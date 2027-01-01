codeunit 50100 MyCodeunit
{
    procedure MyProcedure()
    var
        MyFieldRef: FieldRef;
    begin
        [|MyFieldRef.SetRange('A..B', '<>C')|];
    end;
}

table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }
}
