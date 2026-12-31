codeunit 50100 MyCodeunit
{
    procedure MyProcedure(MyDate: Date; MyCondition: Boolean)
    var
        MyInteger: Integer;
    begin
        // Before
        MyInteger := /* Left */ MyDate.Day() /* Right */; // After
    end;
}
