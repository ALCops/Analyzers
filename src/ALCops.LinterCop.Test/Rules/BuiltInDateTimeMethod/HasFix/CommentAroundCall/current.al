codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date; MyCondition: Boolean)
    var
        MyInteger: Integer;
    begin
        // Before
        MyInteger := /* Left */ [|Date2DMY(MyDate, 1)|] /* Right */; // After
    end;
}
