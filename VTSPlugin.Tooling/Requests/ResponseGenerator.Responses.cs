namespace VTSPlugin.Tooling.Requests;

partial class ResponseGenerator
{
    public static readonly List<ResponseInfo> Responses = [
        new() {
            Name = "APIStateResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#available-examples",
            JsonAPI = """
            {
                "active": true,
                "vTubeStudioVersion": "1.9.0",
                "currentSessionAuthenticated": false
            }
            """,
        },
        new() {
            Name = "AuthenticationTokenResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#authentication",
            JsonAPI = """
            {
                "authenticationToken": "adcd-123-ef09-some-token-string-abcd"
            }
            """,
        },
        new() {
            Name = "APIError",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#authentication",
            JsonAPI = """
            {
                "errorID": 50,
                "message": "User has denied API access for your plugin."
            }
            """,
        },
        new() {
            Name = "AuthenticationResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#authentication",
            JsonAPI = """
            {
                "authenticated": true,
                "reason": "Token valid. The plugin is authenticated for the duration of this session."
            }
            """,
        },
        new() {
            Name = "StatisticsResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#getting-current-vts-statistics",
            JsonAPI = """
            {
                "uptime": 1439384,
                "framerate": 73,
                "vTubeStudioVersion": "1.9.0",
                "allowedPlugins": 7,
                "connectedPlugins": 2,
                "startedWithSteam": true,
                "windowWidth": 1031,
                "windowHeight": 812,
                "windowIsFullscreen": false
            }
            """,
        },
        new() {
            Name = "VTSFolderInfoResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#getting-list-of-vts-folders",
            JsonAPI = """
            {
                "models": "Live2DModels",
                "backgrounds": "Backgrounds",
                "items": "Items",
                "config": "Config",
                "logs": "Logs",
                "backup": "Backup"
            }
            """,
        },
        new() {
            Name = "CurrentModelResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#getting-the-currently-loaded-model",
            JsonAPI = """
            {
                "modelLoaded": true,
                "modelName": "My Currently Loaded Model",
                "modelID": "UniqueIDToIdentifyThisModelBy",
                "vtsModelName": "Model.vtube.json",
                "vtsModelIconName": "ModelIconPNGorJPG.png",
                "live2DModelName": "Model.model3.json",
                "modelLoadTime": 3021,
                "timeSinceModelLoaded": 419903,
                "numberOfLive2DParameters": 29,
                "numberOfLive2DArtmeshes": 136,
                "hasPhysicsFile": true,
                "numberOfTextures": 2,
                "textureResolution": 4096,
                "modelPosition": {
                    "positionX": -0.1,
                    "positionY": 0.4,
                    "rotation": 9.33,
                    "size": -61.9
                }
            }
            """,
        },
        new() {
            Name = "AvailableModelsResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#getting-a-list-of-available-vts-models",
            JsonAPI = """
            {
                "numberOfModels": 2,
                "availableModels": [
                    {
                        "modelLoaded": false,
                        "modelName": "My First Model",
                        "modelID": "UniqueIDToIdentifyThisModelBy1",
                        "vtsModelName": "Model_1.vtube.json",
                        "vtsModelIconName": "ModelIconPNGorJPG_1.png",
                    },
                    {
                        "modelLoaded": true,
                        "modelName": "My Second Model",
                        "modelID": "UniqueIDToIdentifyThisModelBy2",
                        "vtsModelName": "Model_2.vtube.json",
                        "vtsModelIconName": "ModelIconPNGorJPG_1.png"
                    }
                ]
            }
            """,
        },
        new() {
            Name = "ModelLoadResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#loading-a-vts-model-by-its-id",
            JsonAPI = """
            {
                "modelID": "UniqueIDOfModelThatWasJustLoaded"
            }
            """,
        },
        new() {
            Name = "MoveModelResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#moving-the-currently-loaded-vts-model",
            JsonAPI = ""
        },
        new() {
            Name = "HotkeysInCurrentModelResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#requesting-list-of-hotkeys-available-in-current-or-other-vts-model",
            JsonAPI = """
            {
                "modelLoaded": true,
                "modelName": "My Currently Loaded Model",
                "modelID": "UniqueIDOfModel",
                "availableHotkeys": [
                    {
                        "name": "My first hotkey",
                        "type": "ToggleExpression",
                        "description": "Toggles an expression",
                        "file": "myExpression_1.exp3.json",
                        "hotkeyID": "SomeUniqueIdToIdentifyHotkeyWith1",
                        "keyCombination": [],
                                "onScreenButtonID": 8,
                    },
                    {
                        "name": "My second hotkey",
                        "type": "TriggerAnimation",
                        "description": "Triggers an animation",
                        "file": "myAnimation.motion3.json",
                        "hotkeyID": "SomeUniqueIdToIdentifyHotkeyWith2",
                        "keyCombination": [],
                                "onScreenButtonID": -1,
                    },
                    {
                        "name": "My third hotkey",
                        "type": "ChangeVTSModel",
                        "description": "Changes the VTS model",
                        "file": "someOtherModel.vtube.json",
                        "hotkeyID": "SomeUniqueIdToIdentifyHotkeyWith3",
                        "keyCombination": [],
                                "onScreenButtonID": -1,
                    },
                    {
                        "name": "My fourth hotkey",
                        "type": "MoveModel",
                        "description": "Moves the Live2D model",
                        "file": "",
                        "hotkeyID": "SomeUniqueIdToIdentifyHotkeyWith4",
                        "keyCombination": [],
                                "onScreenButtonID": -1,
                    },
                    {
                        "name": "My fifth hotkey",
                        "type": "Unset",
                        "description": "No action set for hotkey",
                        "file": "",
                        "hotkeyID": "SomeUniqueIdToIdentifyHotkeyWith5",
                        "keyCombination": [],
                                "onScreenButtonID": 5
                    }
                ]
            }
            """,
        },
        new() {
            Name = "HotkeyTriggerResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#requesting-execution-of-hotkeys",
            JsonAPI = """
            {
                "hotkeyID": "UniqueIdOfHotkeyThatWasExecuted"
            }
            """,
        },
        new() {
            Name = "ExpressionStateResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#requesting-current-expression-state-list",
            JsonAPI = """
            {
                "modelLoaded": true,
                "modelName": "My Currently Loaded Model",
                "modelID": "UniqueIDOfModel",
                "expressions": [
                    {
                        "name": "myExpression_optional_1",
                        "file": "myExpression_optional_1 .exp3.json",
                        "active": false,
                        "deactivateWhenKeyIsLetGo": false,
                        "autoDeactivateAfterSeconds": false,
                        "secondsRemaining": 0,
                        "usedInHotkeys": [
                            {
                                "name": "Some Hotkey",
                                "id": "SomeUniqueIdToIdentifyHotkeyWith1",
                            },
                            {
                                "name": "Some other Hotkey",
                                "id": "SomeUniqueIdToIdentifyHotkeyWith2"
                            }
                        ],
                        "parameters": [
                            {
                                "name": "SomeLive2DParamID",
                                "value": 0
                            }
                        ]
                    }
                ]
            }
            """,
        },
        new() {
            Name = "ExpressionActivationResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#requesting-activation-or-deactivation-of-expressions",
            JsonAPI = ""
        },
        new() {
            Name = "ArtMeshListResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#requesting-list-of-artmeshes-in-current-model",
            JsonAPI = """
            {
                "modelLoaded": true,
                "numberOfArtMeshNames": 5,
                "numberOfArtMeshTags": 2,
                "artMeshNames": ["ArtMesh1", "ArtMesh2", "HairFront1", "HairFront2", "SomeArtMesh"],
                "artMeshTags": ["my_tag", "SomeOtherTag"],
                "numberOfArtMeshGroups": 2,
                "artMeshGroups": [
                    {
                        "groupID": "5c1dc47c3b7447efa3cdd1bca56f4c27",
                        "groupName": "Model Hair",
                        "numberOfArtMeshesInGroup": 2,
                        "artMeshNames": [
                            "hair_1",
                            "hair_2",
                        ]
                    },
                    {
                        "groupID": "2ed325b7d3dd4f92af8dbc1c47cd3143",
                        "groupName": "empty_group_test",
                        "numberOfArtMeshesInGroup": 0,
                        "artMeshNames": []
                    }
                ]
            }
            """,
        },
        new() {
            Name = "ArtMeshAtPositionResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#requesting-list-of-artmeshes-at-position",
            JsonAPI = """
            {
                "modelLoaded": true,
                "loadedModelID": "d87b771d2902473bbaa0226d03ef4754",
                "loadedModelName": "Akari",
                "modelWasHit": true,
                "checkedPosition": {
                    "x": 0.3,
                    "y": -0.67,
                },
                "windowSize": {
                    "x": 2268,
                    "y": 1243,
                },
                "artMeshHitCount": 2,
                "artMeshHits": [
                    {
                        "artMeshOrder": 0,
                        "isMasked": false,
                        "hitInfo": {
                            "modelID": "d87b771d2902473bbaa0226d03ef4754",
                            "artMeshID": "hair_right6",
                            "angle": 130.80455017089844,
                            "size": 1.0,
                            "vertexID1": 80,
                            "vertexID2": 76,
                            "vertexID3": 75,
                            "vertexWeight1": 0.4725686013698578,
                            "vertexWeight2": 0.07506437599658966,
                            "vertexWeight3": 0.45236700773239136
                        }
                    },
                    {
                        "artMeshOrder": 1,
                        "isMasked": true,
                        "hitInfo": {
                            "modelID": "d87b771d2902473bbaa0226d03ef4754",
                            "artMeshID": "face_skin",
                            "angle": 63.90638732910156,
                            "size": 1.0,
                            "vertexID1": 75,
                            "vertexID2": 71,
                            "vertexID3": 70,
                            "vertexWeight1": 0.3965734839439392,
                            "vertexWeight2": 0.06637920439243317,
                            "vertexWeight3": 0.5370473265647888
                        }
                    }
                ]
            }
            """,
        },
        new() {
            Name = "ColorTintResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#tint-artmeshes-with-color",
            JsonAPI = """
            {
                "matchedArtMeshes": 3
            }
            """,
        },
        new() {
            Name = "SceneColorOverlayInfoResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#getting-scene-lighting-overlay-color",
            JsonAPI = """
            {
                "active": true,
                "itemsIncluded": true,
                "isWindowCapture": false,
                "baseBrightness": 16,
                "colorBoost": 35,
                "smoothing": 6,
                "colorOverlayR": 206,
                "colorOverlayG": 150,
                "colorOverlayB": 153,
                "colorAvgR": 237,
                "colorAvgG": 157,
                "colorAvgB": 162,
                "leftCapturePart": {
                    "active": true,
                    "colorR": 243,
                    "colorG": 231,
                    "colorB": 234,
                },
                "middleCapturePart": {
                    "active": true,
                    "colorR": 230,
                    "colorG": 83,
                    "colorB": 89,
                },
                "rightCapturePart": {
                    "active": false,
                    "colorR": 235,
                    "colorG": 95,
                    "colorB": 101
                }
            }
            """,
        },
        new() {
            Name = "FaceFoundResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#checking-if-face-is-currently-found-by-tracker",
            JsonAPI = """
            {
                "found": true
            }
            """,
        },
        new() {
            Name = "InputParameterListResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#requesting-list-of-available-tracking-parameters",
            JsonAPI = """
            {
                "modelLoaded": true,
                "modelName": "My Currently Loaded Model",
                "modelID": "UniqueIDOfModel",
                "customParameters": [
                    {
                        "name": "MyCustomParamName1",
                        "addedBy": "My Plugin Name",
                        "value": 12.4,
                        "min": -30,
                        "max": 30,
                        "defaultValue": 0,
                    },
                    {
                        "name": "MyCustomParamName2",
                        "addedBy": "My Plugin Name",
                        "value": 0.833,
                        "min": -10,
                        "max": 10,
                        "defaultValue": 0,
                    },
                    {
                        "name": "MyCustomParamName3",
                        "addedBy": "My Other Plugin Name",
                        "value": 0,
                        "min": 0,
                        "max": 1,
                        "defaultValue": 0
                    }
                ],
                "defaultParameters": [
                    {
                        "name": "FaceAngleX",
                        "addedBy": "VTube Studio",
                        "value": 45.78,
                        "min": -30,
                        "max": 30,
                        "defaultValue": 0,
                    },
                    {
                        "name": "FacePositionX",
                        "addedBy": "VTube Studio",
                        "value": 8.33,
                        "min": -10,
                        "max": 10,
                        "defaultValue": 0
                    }
                ]
            }
            """,
        },
        new() {
            Name = "ParameterValueResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#get-the-value-for-one-specific-parameter,-default-or-custom",
            JsonAPI = """
            {
                "name": "MyCustomParamName1",
                "addedBy": "My Plugin Name",
                "value": 12.4,
                "min": -30,
                "max": 30,
                "defaultValue": 0
            }
            """,
        },
        new() {
            Name = "Live2DParameterListResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#get-the-value-for-all-live2d-parameters-in-the-current-model",
            JsonAPI = """
            {
                "modelLoaded": true,
                "modelName": "My Currently Loaded Model",
                "modelID": "UniqueIDOfModel",
                "parameters": [
                    {
                        "name": "MyLive2DParameterID1",
                        "value": 12.4,
                        "min": -30,
                        "max": 30,
                        "defaultValue": 0,
                    },
                    {
                        "name": "MyLive2DParameterID2",
                        "value": 0,
                        "min": 0,
                        "max": 1,
                        "defaultValue": 0
                    }
                ]
            }
            """,
        },
        new() {
            Name = "ParameterCreationResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#adding-new-tracking-parameters-custom-parameters",
            JsonAPI = """
            {
                "parameterName": "MyNewParamName"
            }
            """,
        },
        new() {
            Name = "ParameterDeletionResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#delete-custom-parameters",
            JsonAPI = """
            {
                "parameterName": "MyNewParamName"
            }
            """,
        },
        new() {
            Name = "InjectParameterDataResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#feeding-in-data-for-default-or-custom-parameters",
            JsonAPI = ""
        },
        new() {
            Name = "GetCurrentModelPhysicsResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#getting-physics-settings-of-currently-loaded-vts-model",
            JsonAPI = """
            {
                "modelLoaded": true,
                "modelName": "My Currently Loaded Model",
                "modelID": "UniqueIDOfModel",
                "modelHasPhysics": true,
                "physicsSwitchedOn": true,
                "usingLegacyPhysics": false,
                "physicsFPSSetting": -1,
                "baseStrength": 50,
                "baseWind": 17,
                "apiPhysicsOverrideActive": false,
                "apiPhysicsOverridePluginName": "",
                "physicsGroups": [
                    {
                        "groupID": "PhysicsSetting1",
                        "groupName": "Hair Front Physics",
                        "strengthMultiplier": 1.5,
                        "windMultiplier": 0.3,
                    },
                    {
                        "groupID": "PhysicsSetting2",
                        "groupName": "Clothes Physics",
                        "strengthMultiplier": 1,
                        "windMultiplier": 2
                    }
                ]
            }
            """,
        },
        new() {
            Name = "SetCurrentModelPhysicsResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#overriding-physics-settings-of-currently-loaded-vts-model",
            JsonAPI = ""
        },
        new() {
            Name = "NDIConfigResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#get-and-set-ndi-settings",
            JsonAPI = """
            {
                "setNewConfig": true,
                "ndiActive": true,
                "useNDI5": true,
                "useCustomResolution": true,
                "customWidthNDI": 1024,
                "customHeightNDI": 512
            }
            """,
        },
        new() {
            Name = "ItemListResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#requesting-list-of-available-items-or-items-in-scene",
            JsonAPI = """
            {
                "itemsInSceneCount": 2,
                "totalItemsAllowedCount": 60,
                "canLoadItemsRightNow": true,
                "availableSpots":
            [
                    -30,-29,-28,-27,-26,-25,-24,-23,-22,-21,-20,-19,-18,-17,-16,-15,-14,
                    -13,-12,-11,-10,-9,-8,-7,-6,-5,-4,-3,-2,-1,3,4,5,6,7,8,9,10,11,12,13,
                    14,15,16,17,18,19,20,21,22,23,24,25,26,27,28,29,30,
                ],
                "itemInstancesInScene": [
                    {
                        "fileName": "Ribbon (@denchisoft)",
                        "instanceID": "18de53dc47154b00afdd382a6ebd2194",
                        "order": 1,
                        "type": "Live2D",
                        "censored": false,
                        "flipped": false,
                        "locked": false,
                        "smoothing": 0.0,
                        "framerate": 0.0,
                        "frameCount": -1,
                        "currentFrame": -1,
                        "pinnedToModel": true,
                        "pinnedModelID": "47c71722c5304a039b0570b60a189875",
                        "pinnedArtMeshID": "D_FACE_00",
                        "groupName": "",
                        "sceneName": "",
                        "fromWorkshop": false,
                    },
                    {
                        "fileName": "akari_fly (@walfieee)",
                        "instanceID": "716cddf2e12a438ab5da05bbbf8b341c",
                        "order": 2,
                        "type": "AnimationFolder",
                        "censored": false,
                        "flipped": false,
                        "locked": false,
                        "smoothing": 0.0,
                        "framerate": 15.0,
                        "frameCount": 7,
                        "currentFrame": 0,
                        "pinnedToModel": false,
                        "pinnedModelID": "",
                        "pinnedArtMeshID": "",
                        "groupName": "",
                        "sceneName": "",
                        "fromWorkshop": false
                    }
                ],
                "availableItemFiles": [
                    {
                        "fileName": "Ribbon (@denchisoft)",
                        "type": "Live2D",
                        "loadedCount": 1,
                    },
                    {
                        "fileName": "ANIM_headpat",
                        "type": "AnimationFolder",
                        "loadedCount": 0,
                    },
                    {
                        "fileName": "workshop_2801215328_ANIM_loading gif",
                        "type": "AnimationFolder",
                        "loadedCount": 0,
                    },
                    {
                        "fileName": "akari_fly (@walfieee)",
                        "type": "AnimationFolder",
                        "loadedCount": 1,
                    },
                    {
                        "fileName": "b_woozy (@denchisoft).png",
                        "type": "PNG",
                        "loadedCount": 0
                    }
                ]
            }
            """,
        },
        new() {
            Name = "ItemLoadResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#loading-item-into-the-scene",
            JsonAPI = """
            {
                "instanceID": "SomeUniqueItemInstanceId",
                "fileName": "some_item_name.jpg"
            }
            """,
        },
        new() {
            Name = "ItemUnloadResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#removing-item-from-the-scene",
            JsonAPI = """
            {
                "unloadedItems":
                [
                    {
                    "instanceID": "SomeInstanceId",
                    "fileName": "SomeFileName",
                    },
                    {
                    "instanceID": "SomeOtherInstanceId",
                    "fileName": "SomeFileName"
                    }
                ]
                }
            """,
        },
        new() {
            Name = "ItemAnimationControlResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#controling-items-and-item-animations",
            JsonAPI = """
            {
                "frame": 3,
                "animationPlaying": true
            }
            """,
        },
        new() {
            Name = "ItemMoveResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#moving-items-in-the-scene",
            JsonAPI = """
            {
                "movedItems":
                [
                    {
                        "itemInstanceID": "ItemInstanceId",
                        "success": true,
                        "errorID": -1,
                    },
                    {
                        "itemInstanceID": "SomeOther_ItemInstanceId",
                        "success": false,
                        "errorID": 900
                    }
                ]
            }
            """,
        },
        new() {
            Name = "ItemSortResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#set-item-within-model-sorting-order",
            JsonAPI = """
            {
                "itemInstanceID": "b616cf51fe3444729ccbf6ee54a14d1a",
                "modelLoaded": true,
                "modelID": "d87b771d2902473bbaa0226d03ef4754",
                "modelName": "Akari",
                "loadedModelHadRequestedFrontLayer": true,
                "loadedModelHadRequestedBackLayer": true
            }
            """,
        },
        new() {
            Name = "ArtMeshSelectionResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#asking-user-to-select-artmeshes",
            JsonAPI = """
            {
                "success": true,
                "activeArtMeshes": [
                    "D_BROW_00",
                    "D_EYE_BALL_03",
                    "D_EYE_BALL_02",
                    "D_EYE_BALL_01",
                    "D_EYE_BALL_00",
                    "D_EYE_11",
                ],
                "inactiveArtMeshes": [
                    "D_EAR_06",
                    "D_BODY_00",
                    "D_ARM_R_05"
                ]
            }
            """,
        },
        new() {
            Name = "ItemPinResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#pin-items-to-the-model",
            JsonAPI = """
            {
                "isPinned": true,
                "itemInstanceID": "4a241269394f463ca16b8b21aa636568",
                "itemFileName": "my_test_item_2.png",
            }
            """,
        },
        new() {
            Name = "PostProcessingListResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#get-list-of-post-processing-effects-and-state",
            JsonAPI = """
            {
                "postProcessingSupported": true,
                "postProcessingActive": true,
                "canSendPostProcessingUpdateRequestRightNow": true,
                "restrictedEffectsAllowed": false,
                "presetIsActive": true,
                "activePreset": "some_effects_preset_3",
                "presetCount": 70,
                "activeEffectCount": 5,
                "effectCountBeforeFilter": 29,
                "configCountBeforeFilter": 258,
                "effectCountAfterFilter": 4,
                "configCountAfterFilter": 31,
                "postProcessingEffects": [
                    {
                        "internalID": "color_grading",
                        "enumID": "ColorGrading",
                        "explanation": "Color grading",
                        "effectIsActive": false,
                        "effectIsRestricted": false,
                        "configEntries": [
                            {
                                "internalID": "color_grading-strength",
                                "enumID": "ColorGrading_Strength",
                                "explanation": "Effect on/off",
                                "type": "Float",
                                "activationConfig": true,
                                "floatValue": 0.0,
                                "floatMin": 0.0,
                                "floatMax": 1.0,
                                "floatDefault": 0.0,
                                "intValue": 0,
                                "intMin": 0,
                                "intMax": 0,
                                "intDefault": 0,
                                "colorValue": "",
                                "colorDefault": "",
                                "colorHasAlpha": false,
                                "boolValue": false,
                                "boolDefault": false,
                                "stringValue": "",
                                "stringDefault": "",
                                "sceneItemValue": "",
                                "sceneItemDefault": "",
                            },
                            {
                                "internalID": "color_grading-color_filter",
                                "enumID": "ColorGrading_ColorFilter",
                                "explanation": "Color filter",
                                "type": "color",
                                "activationConfig": false,
                                "floatValue": 0.0,
                                "floatMin": 0.0,
                                "floatMax": 0.0,
                                "floatDefault": 0.0,
                                "intValue": 0,
                                "intMin": 0,
                                "intMax": 0,
                                "intDefault": 0,
                                "colorValue": "FFFFFFFF",
                                "colorDefault": "FFFFFFFF",
                                "colorHasAlpha": false,
                                "boolValue": false,
                                "boolDefault": false,
                                "stringValue": "",
                                "stringDefault": "",
                                "sceneItemValue": "",
                                "sceneItemDefault": ""
                            }
                        ]
                    }
                ],
                "postProcessingPresets": [
                    "My Cool Preset",
                    "some_effects_preset_1",
                    "some_effects_preset_2",
                    "some_effects_preset_3",
                    "test asdf 123456",
                    "blur and color grading",
                ]
            }
            """,
        },
        new() {
            Name = "PostProcessingUpdateResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio#set-post-processing-effects",
            JsonAPI = """
            {
                "postProcessingActive": true,
                "presetIsActive": false,
                "activePreset": "",
                "activeEffectCount": 2
            }
            """,
        },
        new() {
            Name = "EventSubscriptionResponse",
            DocsLink = "https://github.com/DenchiSoft/VTubeStudio/tree/master/Events#subscribing-and-unsubscribing",
            JsonAPI = """
            {
                "subscribedEventCount": 2,
                "subscribedEvents": [
                    "TestEvent",
                    "ModelLoadedEvent"
                ]
            }
            """,
        },
    ];
}
