report 50100 MyReport
{
    ProcessingOnly = true;

    procedure Caller()
    var
        MyReport: Report MyReport;
    begin
        MyReport.MyProcedure();
    end;

    internal procedure [|MyProcedure|]()
    begin
    end;
}
