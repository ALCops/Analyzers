report 50100 MyReport
{
    DefaultRenderingLayout = MyLayout;

    dataset
    {
        dataitem(MyDataItem; MyTable)
        {
            column(DateColumn; [|DT2Date(MyDataItem."My DateTime")|]) { }

            trigger OnAfterGetRecord()
            var
                MyDate: Date;
                MyTime: Time;
                MyInteger: Integer;
            begin
                MyDate := [|DT2Date(MyDataItem."My DateTime")|];
                MyTime := [|DT2Time(MyDataItem."My DateTime")|];
                MyInteger := [|Date2DMY(MyDataItem."My Date", 1)|];
                MyInteger := [|Date2DWY(MyDataItem."My Date", 2)|];
                Evaluate(MyInteger, [|Format(MyDataItem."My Time", 0, '<HOURS24>')|]);
            end;
        }
    }

    rendering
    {
        layout(MyLayout)
        {
            Type = RDLC;
            LayoutFile = 'MyLayout.rdl';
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
