table 50100 MyTable
{
    fields
    {
        field(1; "No."; Integer) { }
        field(2; Name; Text[100]) { }
    }

    protected var
        MyGlobal: Text;

    procedure MyProcedure(var [|Other: Record MyTable|]): Text
    begin
        exit(Other.MyGlobal);
    end;
}
