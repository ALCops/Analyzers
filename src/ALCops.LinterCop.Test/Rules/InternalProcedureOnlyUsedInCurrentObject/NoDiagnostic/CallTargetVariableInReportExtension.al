reportextension 50100 MyReportExtension extends MyReport
{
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

report 50100 MyReport
{
    ProcessingOnly = true;
}
