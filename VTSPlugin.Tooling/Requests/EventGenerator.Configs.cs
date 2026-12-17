namespace VTSPlugin.Tooling.Requests;

static partial class EventGenerator
{
    public static readonly List<EventConfigInfo> Configs = [
        new() {
            Name = "TestEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#test-event",
            JsonAPI = """
            {
                "testMessageForEvent": "text the event will return"
            }
            """,
        },
        new() {
            Name = "ModelLoadedEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#model-loadedunloaded",
            JsonAPI = """
            {
                "modelID": [
                  "OPTIONAL_model_ID_to_filter_for",
                  "OPTIONAL_some_other_model_ID_to_filter_for"
                ]
            }
            """,
        },
        new() {
            Name = "TrackingStatusChangedEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#lostfound-tracking",
            JsonAPI = ""
        },
        new() {
            Name = "BackgroundChangedEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#background-changed",
            JsonAPI = ""
        },
        new() {
            Name = "ModelConfigChangedEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#model-config-modified",
            JsonAPI = ""
        },
        new() {
            Name = "ModelMovedEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#model-movedresizedrotated",
            JsonAPI = ""
        },
        new() {
            Name = "ModelOutlineEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#model-outline-changed",
            JsonAPI = """
            {
                "draw": false
            }
            """,
        },
        new() {
            Name = "HotkeyTriggeredEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#hotkey-triggered",
            JsonAPI = """
            {
                "onlyForAction": "ToggleExpression",
                "ignoreHotkeysTriggeredByAPI": false
            }
            """,
        },
        new() {
            Name = "ExpressionToggledEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#expression-activateddeactivated-event",
            JsonAPI = """
            {
                "sendAllActiveStatesOnSubscription": true,
                "ignoreLive2DItems": false
            }
            """,
        },
        new() {
            Name = "ModelAnimationEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#animation-event-triggered",
            JsonAPI = """
            {
                "ignoreLive2DItems": false,
                "ignoreIdleAnimations": false
            }
            """,
        },
        new() {
            Name = "ItemEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#item-event",
            JsonAPI = """
            {
                "itemInstanceIDs": [ "some_item_instance_id_to_match" ],
                "itemFileNames": [ "some_filename_to_match", "some_other_filename_to_match.gif" ]
            }
            """,
        },
        new() {
            Name = "ModelClickedEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#model-clicked-event",
            JsonAPI = """
            {
                "onlyClicksOnModel": true
            }
            """,
        },
        new() {
            Name = "PostProcessingEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#post-processing-event",
            JsonAPI = ""
        },
        new() {
            Name = "Live2DCubismEditorConnectedEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#live2d-cubism-editor-connected-event",
            JsonAPI = ""
        },
        new() {
            Name = "ArtMeshTrackingEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#track-custom-point-on-artmesh-event",
            JsonAPI = """
            {
                "frequency": 30,
                "trackingPoints": [
                    {
                        "trackingPointID": "Tracked Point on Hair",
                        "artMeshCoords": {
                            "modelID": "d87b771d2902473bbaa0226d03ef4754",
                            "artMeshID": "hair_right6",
                            "vertexID1": 80,
                            "vertexID2": 76,
                            "vertexID3": 75,
                            "vertexWeight1": 0.4725686013698578,
                            "vertexWeight2": 0.07506437599658966,
                            "vertexWeight3": 0.45236700773239136,
                            "angle": 0.0,
                            "size": 1.0,
                        },
                        "visualize": false,
                    },
                    {
                        "trackingPointID": "Some other tracked point 12345",
                        "artMeshCoords": {
                            "modelID": "d87b771d2902473bbaa0226d03ef4754",
                            "artMeshID": "face_skin",
                            "vertexID1": 75,
                            "vertexID2": 71,
                            "vertexID3": 70,
                            "vertexWeight1": 0.3965734839439392,
                            "vertexWeight2": 0.06637920439243317,
                            "vertexWeight3": 0.5370473265647888,
                            "angle": 0.0,
                            "size": 1.0,
                        },
                        "visualize": true
                    }
                ]
            }
            """,
        },
        new() {
            Name = "ArtMeshOutlineEvent",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#track-artmesh-outline-event",
            JsonAPI = """
            {
                "frequency": 15,
                "artMeshes": [
                    {
                        "modelID": "d87b771d2902473bbaa0226d03ef4754",
                        "artMeshID": "hair_right6",
                    },
                    {
                        "modelID": "d87b771d2902473bbaa0226d03ef4754",
                        "artMeshID": "face_skin"
                    }
                ]
            }
            """,
        },
    ];
}
