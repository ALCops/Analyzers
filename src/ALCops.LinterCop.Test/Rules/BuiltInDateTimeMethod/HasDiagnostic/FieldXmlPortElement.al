xmlport 50100 MyXmlPort
{
    schema
    {
        textelement(Root)
        {
            tableelement(MyElement; MyTable)
            {
                trigger OnAfterGetRecord()
                var
                    MyDate: Date;
                    MyTime: Time;
                    MyInteger: Integer;
                begin
                    MyDate := [|DT2Date(MyElement."My DateTime")|];
                    MyTime := [|DT2Time(MyElement."My DateTime")|];
                    MyInteger := [|Date2DMY(MyElement."My Date", 1)|];
                    MyInteger := [|Date2DWY(MyElement."My Date", 2)|];
                    Evaluate(MyInteger, [|Format(MyElement."My Time", 0, '<HOURS24>')|]);
                end;
            }
        }
    }
}

table 50100 MyTable
{
    fields
    {
        field(1; "Entry No."; Integer) { }
        field(2; "My Date"; Date) { }
        field(3; "My Time"; Time) { }
        field(4; "My DateTime"; DateTime) { }
    }
}
