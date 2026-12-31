table 50100 MyTable
{
    fields
    {
        field(1; MyField; Code[20]) { }
    }

    procedure MyProcedure()
    var
        MyValue: Text;
    begin
        [|IsolatedStorage.Get|]('MyKey', MyValue);
    end;
}
